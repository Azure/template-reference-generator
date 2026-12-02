// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.


using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Azure.Bicep.Types.Concrete;
using static TemplateRefGenerator.ConfigLoader;
using static TemplateRefGenerator.RemarksLoader;

namespace TemplateRefGenerator;
public class MarkdownGenerator
{
    private record StaticTypeReference(TypeBase Type) : ITypeReference;

    private readonly ResourceTypeProvider typeProvider;

    public MarkdownGenerator(ResourceTypeProvider typeProvider)
    {
        this.typeProvider = typeProvider;
    }

    public record GroupedTypes(
        string ProviderNamespace,
        ImmutableDictionary<string, ImmutableArray<string>> ResourceTypeByApiVersion)
    {
        public IReadOnlyDictionary<string, string> GetLatestApiVersionByType()
            => ResourceTypeByApiVersion
                .SelectMany(x => x.Value.Select(y => (type: y, version: x.Key)))
                .GroupBy(x => x.type, x => x.version, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.OrderByDescending(y => y, ApiVersionComparer.Instance).First(), StringComparer.OrdinalIgnoreCase);

        public IReadOnlyDictionary<string, ImmutableArray<string>> GetApiVersionsByType()
            => ResourceTypeByApiVersion
                .SelectMany(x => x.Value.Select(y => (type: y, version: x.Key)))
                .GroupBy(x => x.type, x => x.version, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.ToImmutableArray(), StringComparer.OrdinalIgnoreCase);

        public bool HasType(string resourceType, string apiVersion)
            => ResourceTypeByApiVersion.TryGetValue(apiVersion, out var types)
            && types.Contains(resourceType, StringComparer.OrdinalIgnoreCase);
    }

    public record GenerateResult(
        GroupedTypes GroupedTypes,
        ImmutableDictionary<string, string> FilesByPath);

    public record ResourceMetadata(
        string Provider,
        string ResourceType,
        string UnqualifiedResourceType,
        string ApiVersion,
        ResourceType Type,
        bool IsChildResource,
        bool IsParentTypeAvailable);

    public record NamedType(string Name, TypeBase Type);

    public IEnumerable<GroupedTypes> GetGroupedTypes()
    {
        var resourceTypesByProvider = typeProvider.GetResourceTypes()
            .GroupBy(x => Utils.GetProviderNamespace(x.resourceType), StringComparer.OrdinalIgnoreCase);

        foreach (var providerGroup in resourceTypesByProvider)
        {
            var providerNamespace = providerGroup.Key;
            var typesByApiVersion = providerGroup
                .GroupBy(x => x.apiVersion, StringComparer.OrdinalIgnoreCase)
                .ToImmutableDictionary(x => x.Key, x => x.Select(y => y.resourceType).ToImmutableArray(), StringComparer.OrdinalIgnoreCase);

            yield return new(providerNamespace, typesByApiVersion);
        }
    }

    public static IEnumerable<KeyValuePair<string, ObjectTypeProperty>> GetOrderedWritableProperties(IEnumerable<KeyValuePair<string, ObjectTypeProperty>> properties)
        => properties.Where(x => !x.Value.Flags.HasFlag(ObjectTypePropertyFlags.ReadOnly))
            .OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase);

    private static string GetHeading(ResourceMetadata resource, bool isLatestVersionPage, bool isReadOnly)
    {
        var pageTitle = isLatestVersionPage ? resource.ResourceType : $"{resource.ResourceType} {resource.ApiVersion}";
        var apiVersion = isLatestVersionPage ? "latest" : resource.ApiVersion;
        var description = isReadOnly
            ? $"Azure {resource.ResourceType} reference for retrieving the resource. API version {apiVersion}"
            : $"Azure {resource.ResourceType} syntax and properties to use in Azure Resource Manager templates for deploying the resource. API version {apiVersion}";

        return $"""
---
title: {pageTitle}
description: {description}
zone_pivot_groups: deployment-languages-reference
ms.service: azure-resource-manager
ms.topic: reference
---
""";
    }

    public static bool IsReadOnlyResource(ResourceType resourceType)
        => Utils.HasWritableScope(resourceType, ScopeType.None);

    private static string GetApiVersionLinks(GroupedTypes groupedTypes, ResourceMetadata resource, bool isLatestVersionPage)
    {
        var pathDepth = resource.UnqualifiedResourceType.Split('/').Length;
        if (isLatestVersionPage)
        {
            // The latest pages are one level higher than the other pages
            pathDepth--;
        }

        var pathPrefix = string.Concat(Enumerable.Repeat("../", pathDepth));

        var otherApiVersions = groupedTypes.ResourceTypeByApiVersion
            .Where(x => x.Value.Contains(resource.ResourceType, StringComparer.OrdinalIgnoreCase))
            .Where(x => !StringComparer.OrdinalIgnoreCase.Equals(resource.ApiVersion))
            .Select(x => x.Key)
            .OrderByDescending(x => x, ApiVersionComparer.Instance);
        
        var resourceTypePageName = resource.UnqualifiedResourceType.ToLowerInvariant();

        var sb = new StringBuilder();
        sb.Append($"""
> [!div class="op_single_selector" title1="API Versions:"]
> - [Latest]({pathPrefix}{resourceTypePageName}.md)

""");

        foreach (var otherApiVersion in otherApiVersions)
        {
            var apiVersionLower = otherApiVersion.ToLowerInvariant();
        sb.Append($"""
> - [{apiVersionLower}]({pathPrefix}{apiVersionLower}/{resourceTypePageName}.md)

""");
        }

        return sb.ToString();
    }

    private static string GetResourceRemarks(ResourceMetadata resource, RemarksFile remarks)
    {
        var resourceRemarks = remarks.GetResourceRemarks(resource).ToArray();

        if (!resourceRemarks.Any())
        {
            return "";
        }

        var sb = new StringBuilder();
        sb.Append($"""
## Remarks


""");

        foreach (var resourceRemark in resourceRemarks)
        {
            sb.Append($"""
{resourceRemark.Description}


""");
        }

        return sb.ToString();
    }

    private static string? GetBicepQuickstartsSection(SamplesFile samples, ResourceMetadata resource)
    {
        var matchingLinks = samples.QuickstartLinks
            .Where(x => x.ResourceTypes.Contains(resource.ResourceType, StringComparer.OrdinalIgnoreCase))
            .Where(x => x.HasBicep)
            .OrderBy(x => x.Title).ToArray();

        if (!matchingLinks.Any())
        {
            return null;
        }

        var sb = new StringBuilder();
        sb.Append($"""
### Azure Quickstart Samples

The following {MarkdownUtils.GetLink("Azure Quickstart templates", "https://aka.ms/azqst")} contain Bicep samples for deploying this resource type.

> [!div class="mx-tableFixed"]
> | Bicep File | Description |
> | ----- | ----- |

""");
        foreach (var link in matchingLinks)
        {
            var bicepUrl = $"https://github.com/Azure/azure-quickstart-templates/tree/master/{link.Path}/main.bicep";
            var description = MarkdownUtils.ConvertDocsLinks(link.Description);

            sb.Append($"""
> | [{link.Title}]({bicepUrl}) | {MarkdownUtils.Escape(description)} |

""");
        }

        sb.AppendLine("");

        return sb.ToString();
    }

    private static string GetJsonQuickstartsSection(SamplesFile samples, ResourceMetadata resource)
    {
        var matchingLinks = samples.QuickstartLinks
            .Where(x => x.ResourceTypes.Contains(resource.ResourceType, StringComparer.OrdinalIgnoreCase))
            .OrderBy(x => x.Title).ToArray();

        if (!matchingLinks.Any())
        {
            return "";
        }

        var sb = new StringBuilder();
        sb.Append($"""
### Azure Quickstart Templates

The following {MarkdownUtils.GetLink("Azure Quickstart templates", "https://aka.ms/azqst")} deploy this resource type.

> [!div class="mx-tableFixed"]
> | Template | Description |
> | ----- | ----- |

""");
        foreach (var link in matchingLinks)
        {
            var templateUrl = $"https://github.com/Azure/azure-quickstart-templates/tree/master/{link.Path}";
            var rawTemplateUrl = $"https://raw.githubusercontent.com/Azure/azure-quickstart-templates/master/{link.Path}/azuredeploy.json";
            var deployUrl = $"https://portal.azure.com/#create/Microsoft.Template/uri/{Uri.EscapeDataString(rawTemplateUrl)}";
            var description = MarkdownUtils.ConvertDocsLinks(link.Description);

            sb.Append($"""
> | [{link.Title}]({templateUrl})<br><br>[![Deploy to Azure](~/media/deploy-to-azure.svg)]({deployUrl}) | {MarkdownUtils.Escape(description)} |

""");
        }

        sb.AppendLine("");

        return sb.ToString();
    }

    private static string? GetAvmSection(SamplesFile samples, AvmLinkType linkType, ResourceMetadata resource)
    {
        var matchingLinks = samples.AvmLinks
            .Where(x => StringComparer.OrdinalIgnoreCase.Equals(x.ResourceType, resource.ResourceType))
            .Where(x => x.Type == linkType)
            .OrderBy(x => x.Title).ToArray();

        if (!matchingLinks.Any())
        {
            return null;
        }

        var sb = new StringBuilder();
        sb.Append($"""
### Azure Verified Modules

The following {MarkdownUtils.GetLink("Azure Verified Modules", "https://aka.ms/avm")} can be used to deploy this resource type.

> [!div class="mx-tableFixed"]
> | Module | Description |
> | ----- | ----- |

""");
        foreach (var link in matchingLinks)
        {
            var description = MarkdownUtils.ConvertDocsLinks(link.Description);

            sb.Append($"""
> | [{link.Title}]({link.RepoUrl}) | {MarkdownUtils.Escape(description)} |

""");
        }

        sb.AppendLine("");

        return sb.ToString();
    }

    private static string GetBicepZone(ConfigLoader configLoader, RemarksLoader remarksLoader, ResourceMetadata resource, ImmutableArray<NamedType> namedTypes, RemarksFile remarks, int anchorIndex, bool isReadOnly)
    {
        var sb = new StringBuilder();
        sb.Append($"""
::: zone pivot="deployment-language-bicep"

## Bicep resource definition

""");
        sb.AppendLine();

        if (isReadOnly)
        {
            sb.Append($"""
The {resource.UnqualifiedResourceType} resource type is read-only and cannot be deployed. Existing instances can be retrieved through resource provider operations.

""");
        }
        else
        {
            sb.Append($"""
The {resource.UnqualifiedResourceType} resource type can be deployed with operations that target: 


""");

            if (Utils.HasWritableScope(resource.Type, ScopeType.Tenant))
            {
                sb.Append($"""
* **Tenant** - See {MarkdownUtils.GetLink("tenant deployment commands", "/azure/azure-resource-manager/bicep/deploy-to-tenant")}
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.ManagementGroup))
            {
                sb.Append($"""
* **Management groups** - See {MarkdownUtils.GetLink("management group deployment commands", "/azure/azure-resource-manager/bicep/deploy-to-management-group")}
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.Subscription))
            {
                sb.Append($"""
* **Subscription** - See {MarkdownUtils.GetLink("subscription deployment commands", "/azure/azure-resource-manager/bicep/deploy-to-subscription")}
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.ResourceGroup))
            {
                sb.Append($"""
* **Resource groups** - See {MarkdownUtils.GetLink("resource group deployment commands", "/azure/azure-resource-manager/bicep/deploy-to-resource-group")}
""");
            }
        }

        sb.Append($"""


For a list of changed properties in each API version, see {MarkdownUtils.GetLink("change log", $"~/{resource.Provider.ToLowerInvariant()}/change-log/{resource.UnqualifiedResourceType.ToLowerInvariant()}.md")}.

""");
        sb.AppendLine();

        if (!isReadOnly)
        {
            sb.Append(GenerateOptionalSection("Usage Examples", [
GetBicepSamplesSection(remarksLoader, resource, remarks),
GetAvmSection(configLoader.GetSamples(), AvmLinkType.Bicep, resource),
GetBicepQuickstartsSection(configLoader.GetSamples(), resource),
]));

            var samples = CodeSampleGenerator.GetExample(resource, namedTypes, CodeSampleGenerator.Flavor.Bicep);

            sb.Append($"""

## Resource format

To create a {resource.ResourceType} resource, add the following Bicep to your template.

```bicep
{samples.MainSample}
```

""");

            sb.Append(GetDeploymentRemarks(resource, remarks, DeploymentType.Bicep));

            foreach (var (discObjectType, discSamples) in samples.DiscrimatedSamples)
            {
                sb.Append($"""
### {discObjectType.Name} objects

Set the **{discObjectType.Discriminator}** property to specify the type of object.


""");

                foreach (var discSample in discSamples)
                {
                    sb.Append($"""
For **{discSample.DiscriminatorValue}**, use:

```bicep
{discSample.Sample}
```


""");
                }
            }
        }

        sb.Append(GenerateOptionalSection("Property Values", [
            GetPropertyValues(resource, DeploymentType.Bicep, namedTypes, remarks, anchorIndex),
        ]));

        sb.Append($"""

::: zone-end

""");

        return sb.ToString();
    }

    private static string GenerateOptionalSection(string heading, string?[] sections)
    {
        var sb = new StringBuilder();

        if (!sections.Any(x => x is {}))
        {
            return "";
        }

        sb.Append($"""
## {heading}

""");

        foreach (var section in sections)
        {
            if (section is {})
            {
                sb.Append(section);
            }
        }

        return sb.ToString();
    }


    private static string GetArmTemplateZone(ConfigLoader configLoader, RemarksLoader remarksLoader, ResourceMetadata resource, ImmutableArray<NamedType> namedTypes, RemarksFile remarks, int anchorIndex, bool isReadOnly)
    {
        var sb = new StringBuilder();
        sb.Append($"""
::: zone pivot="deployment-language-arm-template"

## ARM template resource definition

""");
        sb.AppendLine();

        if (isReadOnly)
        {
            sb.Append($"""
The {resource.UnqualifiedResourceType} resource type is read-only and cannot be deployed. Existing instances can be retrieved through resource provider operations.

""");
        }
        else
        {
            sb.Append($"""
The {resource.UnqualifiedResourceType} resource type can be deployed with operations that target: 


""");

            if (Utils.HasWritableScope(resource.Type, ScopeType.Tenant))
            {
                sb.Append($"""
* **Tenant** - See {MarkdownUtils.GetLink("tenant deployment commands", "/azure/azure-resource-manager/templates/deploy-to-tenant")}
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.ManagementGroup))
            {
                sb.Append($"""
* **Management groups** - See {MarkdownUtils.GetLink("management group deployment commands", "/azure/azure-resource-manager/templates/deploy-to-management-group")}
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.Subscription))
            {
                sb.Append($"""
* **Subscription** - See {MarkdownUtils.GetLink("subscription deployment commands", "/azure/azure-resource-manager/templates/deploy-to-subscription")}
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.ResourceGroup))
            {
                sb.Append($"""
* **Resource groups** - See {MarkdownUtils.GetLink("resource group deployment commands", "/azure/azure-resource-manager/templates/deploy-to-resource-group")}
""");
            }
        }

        sb.Append($"""

For a list of changed properties in each API version, see {MarkdownUtils.GetLink("change log", $"~/{resource.Provider.ToLowerInvariant()}/change-log/{resource.UnqualifiedResourceType.ToLowerInvariant()}.md")}.

""");
        sb.AppendLine();

        if (!isReadOnly)
        {
            sb.Append(GenerateOptionalSection("Usage Examples", [
GetArmTemplateSamplesSection(remarksLoader, resource, remarks),
GetJsonQuickstartsSection(configLoader.GetSamples(), resource),
]));

            var samples = CodeSampleGenerator.GetExample(resource, namedTypes, CodeSampleGenerator.Flavor.Json);

            sb.Append($"""

## Resource format

To create a {resource.ResourceType} resource, add the following JSON to your template.

```json
{samples.MainSample}
```

""");

            sb.Append(GetDeploymentRemarks(resource, remarks, DeploymentType.Json));

            foreach (var (discObjectType, discSamples) in samples.DiscrimatedSamples)
            {
                sb.Append($"""
### {discObjectType.Name} objects

Set the **{discObjectType.Discriminator}** property to specify the type of object.


""");

                foreach (var discSample in discSamples)
                {
                    sb.Append($"""
For **{discSample.DiscriminatorValue}**, use:

```json
{discSample.Sample}
```


""");
                }
            }
        }

        sb.Append(GenerateOptionalSection("Property Values", [
            GetPropertyValues(resource, DeploymentType.Json, namedTypes, remarks, anchorIndex),
        ]));

        sb.Append($"""

::: zone-end

""");

        return sb.ToString();
    }

    private static string GetTerraformZone(ConfigLoader configLoader, RemarksLoader remarksLoader, ResourceMetadata resource, ImmutableArray<NamedType> namedTypes, RemarksFile remarks, int anchorIndex, bool isReadOnly)
    {
        var sb = new StringBuilder();
        sb.Append($"""
::: zone pivot="deployment-language-terraform"

## Terraform (AzAPI provider) resource definition

""");
        sb.AppendLine();

        if (isReadOnly)
        {
            sb.Append($"""
The {resource.UnqualifiedResourceType} resource type is read-only and cannot be deployed. Existing instances can be retrieved through resource provider operations.

""");
        }
        else
        {
            sb.Append($"""
The {resource.UnqualifiedResourceType} resource type can be deployed with operations that target: 


""");

            if (Utils.HasWritableScope(resource.Type, ScopeType.Tenant))
            {
                sb.Append($"""
* **Tenant**
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.ManagementGroup))
            {
                sb.Append($"""
* **Management groups**
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.Subscription))
            {
                sb.Append($"""
* **Subscription**
""");
            }

            if (Utils.HasWritableScope(resource.Type, ScopeType.ResourceGroup))
            {
                sb.Append($"""
* **Resource groups**
""");
            }
        }

        sb.Append($"""

For a list of changed properties in each API version, see {MarkdownUtils.GetLink("change log", $"~/{resource.Provider.ToLowerInvariant()}/change-log/{resource.UnqualifiedResourceType.ToLowerInvariant()}.md")}.

""");
        sb.AppendLine();

        if (!isReadOnly)
        {
            sb.Append(GenerateOptionalSection("Usage Examples", [
GetTerraformSamplesSection(remarksLoader, resource, remarks),
GetAvmSection(configLoader.GetSamples(), AvmLinkType.Terraform, resource),
]));

            var samples = CodeSampleGenerator.GetExample(resource, namedTypes, CodeSampleGenerator.Flavor.Terraform);

            sb.Append($"""

## Resource format

To create a {resource.ResourceType} resource, add the following Terraform to your template.

```terraform
{samples.MainSample}
```

""");

            sb.Append(GetDeploymentRemarks(resource, remarks, DeploymentType.Terraform));

            foreach (var (discObjectType, discSamples) in samples.DiscrimatedSamples)
            {
                sb.Append($"""
### {discObjectType.Name} objects

Set the **{discObjectType.Discriminator}** property to specify the type of object.


""");

                foreach (var discSample in discSamples)
                {
                    sb.Append($"""
For **{discSample.DiscriminatorValue}**, use:

```terraform
{discSample.Sample}
```


""");
                }
            }
        }

        sb.Append(GenerateOptionalSection("Property Values", [
            GetPropertyValues(resource, DeploymentType.Terraform, namedTypes, remarks, anchorIndex),
        ]));

        sb.Append($"""

::: zone-end

""");

        return sb.ToString();
    }

    private static string? GetBicepSamplesSection(RemarksLoader remarksLoader, ResourceMetadata resource, RemarksFile remarks)
        => GetSamplesSection(remarksLoader, resource, remarks.GetBicepSamples(resource), DeploymentType.Bicep, "Bicep Samples", "bicep");

    private static string? GetTerraformSamplesSection(RemarksLoader remarksLoader, ResourceMetadata resource, RemarksFile remarks)
        => GetSamplesSection(remarksLoader, resource, remarks.GetTerraformSamples(resource), DeploymentType.Terraform, "Terraform Samples", "terraform");

    private static string? GetArmTemplateSamplesSection(RemarksLoader remarksLoader, ResourceMetadata resource, RemarksFile remarks)
        => GetSamplesSection(remarksLoader, resource, remarks.GetArmTemplateSamples(resource), DeploymentType.Json, "ARM Template Samples", "json");

    private static string? GetSamplesSection(RemarksLoader remarksLoader, ResourceMetadata resource, IEnumerable<CodeSample> samples, DeploymentType deploymentType, string heading, string codeLanguage)
    {
        var samplesArray = samples.ToArray();

        if (!samplesArray.Any())
        {
            return null;
        }

        var sb = new StringBuilder();
        sb.Append($"""
### {heading}


""");

        foreach (var sample in samplesArray)
        {
            var code = remarksLoader.GetCodeSample(resource.Provider, sample);

            sb.Append($"""
{sample.Description}

{GetSampleApiVersionNote(resource, deploymentType, code)}```{codeLanguage}
{code}
```

""");
        }

        return sb.ToString();
    }

    public static string GetSampleApiVersionNote(ResourceMetadata resource, DeploymentType deploymentType, string code)
    {
        var type = Regex.Escape(resource.ResourceType);
        var pattern = deploymentType switch {
            DeploymentType.Bicep => $"'{type}@([^']+)'",
            DeploymentType.Terraform => $"\"{type}@([^\"]+)\"",
            _ => $"\"type\"\\s*:\\s*\"{type}\"\\s*,\\s*\"apiVersion\"\\s*:\\s*\"([^\"]+)\"",
        };

        var sampleApiVersions = Regex.Matches(code, pattern, RegexOptions.IgnoreCase)
            .Select(x => x.Groups[1].Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (!sampleApiVersions.Any() ||
            sampleApiVersions.Contains(resource.ApiVersion, StringComparer.OrdinalIgnoreCase))
        {
            return "";
        }

        var versionText = string.Join(", ", sampleApiVersions.Select(x => $"`{x}`"));
        return $"""
> [!NOTE]
> This sample uses API version {versionText}, but this page documents API version `{resource.ApiVersion}`. Some properties might differ between versions.


""";
    }

    private static string GetDeploymentRemarks(ResourceMetadata resource, RemarksFile remarks, DeploymentType deploymentType)
    {
        var sb = new StringBuilder();
        
        foreach (var deploymentRemark in remarks.GetDeploymentRemarks(resource, deploymentType))
        {
            sb.Append($"""
> [!NOTE]
> {deploymentRemark.Description}


""");
        }

        return sb.ToString();
    }

    private static ImmutableArray<NamedType> GetNamedTypes(ResourceMetadata resource)
    {
        HashSet<TypeBase> visited = new();
        Queue<TypeBase> queue = new();
        List<NamedType> namedTypes = new();

        queue.Enqueue(resource.Type);

        while (queue.Any())
        {
            var type = queue.Dequeue();
            if (visited.Contains(type))
            {
                continue;
            }
            visited.Add(type);

            switch (type)
            {
                case ResourceType resourceType:
                    queue.Enqueue(resourceType.Body.Type);
                    break;

                case ObjectType objectType:
                    namedTypes.Add(new(objectType.Name, type));
                    foreach (var (_, prop) in GetOrderedWritableProperties(objectType.Properties))
                    {
                        queue.Enqueue(prop.Type.Type);
                    }
                    if (objectType.AdditionalProperties != null)
                    {
                        queue.Enqueue(objectType.AdditionalProperties.Type);
                    }
                    break;
                case DiscriminatedObjectType discObjectType:
                    namedTypes.Add(new(discObjectType.Name, type));
                    foreach (var (_, prop) in GetOrderedWritableProperties(discObjectType.BaseProperties))
                    {
                        queue.Enqueue(prop.Type.Type);
                    }
                    foreach (var element in discObjectType.Elements.Values)
                    {
                        queue.Enqueue(element.Type);
                    }
                    break;
                case ArrayType arrayType:
                    if (arrayType.ItemType != null)
                    {
                        queue.Enqueue(arrayType.ItemType.Type);
                    }
                    break;
                case UnionType unionType:
                    foreach (var element in unionType.Elements)
                    {
                        queue.Enqueue(element.Type);
                    }
                    break;                
            }
        }

        return [.. namedTypes];
    }

    private static string Br => "<br />";

    private static string JoinWithBr(IEnumerable<string> values)
        => string.Join(Br, values);

    private static string GetTypeValue(TypeBase type, int anchorIndex)
        => type switch {
            UnionType unionType when unionType.Elements.Select(x => x.Type).OfType<StringLiteralType>() is {} elements
                => string.Join(", ", elements.Select(x => Code($"'{x.Value}'")).OrderBy(x => x, StringComparer.OrdinalIgnoreCase)),
            ArrayType arrayType when arrayType.ItemType.Type is UnionType
                => $"String array containing any of:{Br}{GetTypeValue(arrayType.ItemType.Type, anchorIndex)}",
            _ => FormatTypeReference(GetTypeReference(type, anchorIndex)),
        };

    private record TypeReference(string Text, string? Anchor = null, string Constraints = "");

    private static string Code(string value) => $"`{value}`";

    private static string FormatTypeReference(TypeReference reference)
        => (reference.Anchor is not null ? MarkdownUtils.GetLink(Code(reference.Text), reference.Anchor) : Code(reference.Text)) + reference.Constraints;

    private static TypeReference GetTypeReference(TypeBase type, int anchorIndex)
    {
        var anchorSuffix = anchorIndex > 0 ? $"-{anchorIndex}" : "";
        switch (type)
        {
            case StringLiteralType stringLiteral:
                return new($"'{stringLiteral.Value}'");
            case IntegerType intType:
                return new("int", Constraints: GetConstraintText(intType));
            case BooleanType:
                return new("bool");
            case AnyType:
                return new("any");
            case StringType stringType:
                return new("string", Constraints: GetConstraintText(stringType));
            case ObjectType objectType:
                return new(objectType.Name, MarkdownUtils.GetDocAnchor($"{objectType.Name}{anchorSuffix}"));
            case DiscriminatedObjectType objectType:
                return new(objectType.Name, MarkdownUtils.GetDocAnchor($"{objectType.Name}{anchorSuffix}"));
            case ArrayType arrayType:
                var item = GetTypeReference(arrayType.ItemType.Type, anchorIndex);
                return item with { Text = $"{item.Text}[]" };
            default:
                throw new NotImplementedException($"Type {type.GetType()} not implemented");
        }
    }

    private static string? GetRangeText(string label, long? min, long? max)
        => (min, max) switch {
            (not null, not null) when min == max => $"{label} {min}",
            (not null, not null) => $"{label} {min} to {max}",
            (not null, null) => $"min {label} {min}",
            (null, not null) => $"max {label} {max}",
            _ => null,
        };

    private static string FormatConstraints(IEnumerable<string?> constraints, string? footnote = null)
    {
        var lines = new List<string>();
        if (constraints.OfType<string>().ToArray() is { Length: > 0 } nonNull)
        {
            lines.Add($"Constraints: {string.Join("; ", nonNull)}");
        }
        if (footnote is not null)
        {
            lines.Add(footnote);
        }

        return lines.Any() ? Br + JoinWithBr(lines) : "";
    }

    private static string GetConstraintText(StringType stringType)
        => FormatConstraints(
            [
                GetRangeText("length", stringType.MinLength, stringType.MaxLength),
                stringType.Pattern is not null ? $"pattern `{stringType.Pattern}`" : null,
            ],
            stringType.Sensitive is true ? "Sensitive value. Pass in as a secure parameter." : null);

    private static string GetConstraintText(IntegerType intType)
        => FormatConstraints([GetRangeText("value", intType.MinValue, intType.MaxValue)]);

    private record PropertyData(
        string Name,
        string? Description,
        string Type,
        bool IsRequired = false);

    private static IEnumerable<PropertyData> GetProperties(
        ResourceMetadata resource,
        DeploymentType deploymentType,
        string typeName,
        IReadOnlyDictionary<string, ObjectTypeProperty> properties,
        IEnumerable<PropertyRemark> propertyRemarks,
        int anchorIndex)
    {
        var remarksByPropertyName = propertyRemarks.ToDictionary(x => x.PropertyName, StringComparer.OrdinalIgnoreCase);
        var isResourceType = (typeName == resource.ResourceType);

        if (isResourceType)
        {
            switch (deploymentType)
            {
                case DeploymentType.Bicep:
                    if (Utils.IsChildResource(resource.UnqualifiedResourceType))
                    {
                        var parentType = Utils.GetParentResource(resource.ResourceType);
                        var parentTypeUnqualified = Utils.GetParentResource(resource.UnqualifiedResourceType);

                        yield return new(
                            "parent",
                            $"In Bicep, you can specify the parent resource for a child resource. You only need to add this property when the child resource is declared outside of the parent resource.{Br}{Br}For more information, see {MarkdownUtils.GetLink("Child resource outside parent resource", "/azure/azure-resource-manager/bicep/child-resource-name-type#outside-parent-resource")}.",
                            $"Symbolic name for resource of type: {GetParentResourceNameWithOptionalLink(resource)}");
                    }
                    else if (Utils.HasWritableScope(resource.Type, ScopeType.Extension))
                    {
                        yield return new(
                            "scope",
                            "Use when creating a resource at a scope that is different than the deployment scope.",
                            $"Set this property to the symbolic name of a resource to apply the {MarkdownUtils.GetLink("extension resource", "/azure/azure-resource-manager/bicep/scope-extension-resources")}.");
                    }
                    break;
                case DeploymentType.Terraform:
                    if (Utils.IsChildResource(resource.UnqualifiedResourceType))
                    {
                        var parentType = Utils.GetParentResource(resource.ResourceType);
                        var parentTypeUnqualified = Utils.GetParentResource(resource.UnqualifiedResourceType);

                        yield return new(
                            "parent_id",
                            $"The ID of the resource that is the parent for this resource.",
                            $"ID for resource of type: {GetParentResourceNameWithOptionalLink(resource)}");
                    }
                    else if (Utils.HasWritableScope(resource.Type, ScopeType.Extension))
                    {
                        yield return new(
                            "parent_id",
                            "The ID of the resource to apply this extension resource to.",
                            Code("string"),
                            IsRequired: true);
                    }

                    yield return new(
                        "type",
                        "The resource type",
                        Code($"\"{resource.ResourceType}@{resource.ApiVersion}\""),
                        IsRequired: true);
                    break;
                case DeploymentType.Json:
                    yield return new(
                        "type",
                        "The resource type",
                        Code($"'{resource.ResourceType}'"),
                        IsRequired: true);
                    yield return new(
                        "apiVersion",
                        "The api version",
                        Code($"'{resource.ApiVersion}'"),
                        IsRequired: true);
                    break;
            }
        }

        foreach (var (propName, prop) in GetOrderedWritableProperties(properties))
        {
            if (isResourceType && propName == "tags")
            {
                var tagsType = deploymentType != DeploymentType.Terraform ?
                    $"Dictionary of tag names and values. See {MarkdownUtils.GetLink("Tags in templates", "/azure/azure-resource-manager/management/tag-resources#arm-templates")}" :
                    "Dictionary of tag names and values.";

                yield return new(
                    "tags",
                    "Resource tags",
                    tagsType);
                continue;
            }

            var remark = remarksByPropertyName.TryGetValue(propName, out var value) ? value : null;
            var description = remark?.Description ?? prop.Description;

            yield return new(
                propName,
                description,
                GetTypeValue(prop.Type.Type, anchorIndex),
                prop.Flags.HasFlag(ObjectTypePropertyFlags.Required));
        }
    }

    public static string GetPropertyValues(ResourceMetadata resource, DeploymentType deploymentType, ImmutableArray<NamedType> namedTypes, RemarksFile remarks, int anchorIndex)
    {
        var anchorSuffix = anchorIndex > 0 ? $"-{anchorIndex}" : "";
        var remarksByObjectName = remarks.GetPropertyRemarks(resource).ToLookup(x => x.ObjectName, StringComparer.OrdinalIgnoreCase);

        var sb = new StringBuilder();
        void writeHeading(string name) {
                    sb.Append($"""
### {name}

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |

""");
        }

        void writeProperties(string typeName, IReadOnlyDictionary<string, ObjectTypeProperty> properties) {
            var remarksByPropertyName = remarksByObjectName[typeName]
                .ToDictionary(x => x.PropertyName, StringComparer.OrdinalIgnoreCase);

            var propertyData = GetProperties(resource, deploymentType, typeName, properties, remarksByObjectName[typeName], anchorIndex)
                .OrderByDescending(x => x.IsRequired)
                .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var property in propertyData)
            {
                var description = MarkdownUtils.ConvertDocsLinks(property.Description ?? "");
                var required = property.IsRequired ? "Yes" : "No";

                sb.Append($"""
| {property.Name} | {required} | {MarkdownUtils.Escape(description)} | {property.Type} |

""");
            }
        }

        foreach (var (name, type) in GetOrderedTypes(resource, namedTypes))
        {
            switch (type)
            {
                case ObjectType objectType: {
                    writeHeading(name);
                    writeProperties(name, objectType.Properties);
                    sb.AppendLine("");
                    break;
                }
                case DiscriminatedObjectType discType: {
                    var typeLookup = discType.Elements
                        .ToDictionary(x => x.Key, x => (x.Value.Type as ObjectType)!);


                    if (typeLookup.Values.Any(x => x is null))
                    {
                        throw new InvalidOperationException($"Expected all discriminated elements to be objects");
                    }

                    var discriminatorProperty = new ObjectTypeProperty(
                        new StaticTypeReference(new UnionType(discType.Elements.Keys
                            .Select(x => new StaticTypeReference(new StringLiteralType(x)))
                            .ToList())),
                        ObjectTypePropertyFlags.Required,
                        string.Join(' ', typeLookup.Select(x => $"Set to '{x.Key}' for type {MarkdownUtils.GetLink(x.Value.Name, MarkdownUtils.GetDocAnchor($"{x.Value.Name}{anchorSuffix}"))}.")));

                    writeHeading(name);
                    writeProperties(name, discType.BaseProperties.ToImmutableDictionary().Add(discType.Discriminator, discriminatorProperty));
                    sb.AppendLine("");
                    break;
                }
            }
            
        }

        return sb.ToString();
    }

    public static IEnumerable<NamedType> GetOrderedTypes(ResourceMetadata resource, ImmutableArray<NamedType> namedTypes)
        => namedTypes
            // We want to order top-level resource properties above all other types
            .OrderBy(x => x.Name == resource.ResourceType ? 0 : 1)
            .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase);

    public static string GenerateMarkdown(GroupedTypes groupedTypes, ResourceType resourceType, ConfigLoader configLoader, RemarksLoader remarksLoader, bool isLatestVersionPage)
    {
        var resourceTypeName = resourceType.Name.Split('@')[0];
        var apiVersion = resourceType.Name.Split('@')[1];
        var providerNamespace = Utils.GetProviderNamespace(resourceTypeName);
        var unqualifiedResourceType = Utils.GetUnqualifiedType(resourceTypeName);
        var isChildResource = Utils.IsChildResource(unqualifiedResourceType);
        var isParentTypeAvailable = isChildResource && groupedTypes.HasType(Utils.GetParentResource(resourceTypeName), apiVersion);

        var resource = new ResourceMetadata(
            Provider: providerNamespace,
            ResourceType: resourceTypeName,
            UnqualifiedResourceType: unqualifiedResourceType,
            ApiVersion: apiVersion,
            Type: resourceType,
            IsChildResource: isChildResource,
            IsParentTypeAvailable: isParentTypeAvailable);

        var namedTypes = GetNamedTypes(resource);
        var remarks = remarksLoader.GetRemarks(providerNamespace);
        var isReadOnly = IsReadOnlyResource(resource.Type);
        var pageTitle = isLatestVersionPage ? $"{resource.Provider} {resource.UnqualifiedResourceType}" : $"{resource.Provider} {resource.UnqualifiedResourceType} {resource.ApiVersion}";

        return $"""
{GetHeading(resource, isLatestVersionPage, isReadOnly)}
# {pageTitle}

{GetApiVersionLinks(groupedTypes, resource, isLatestVersionPage)}
{GetResourceRemarks(resource, remarks)}
{GetBicepZone(configLoader, remarksLoader, resource, namedTypes, remarks, 0, isReadOnly)}
{GetArmTemplateZone(configLoader, remarksLoader, resource, namedTypes, remarks, 1, isReadOnly)}
{GetTerraformZone(configLoader, remarksLoader, resource, namedTypes, remarks, 2, isReadOnly)}
""";
    }

    private static string GetParentResourceNameWithOptionalLink(ResourceMetadata resource)
    {
        if (!resource.IsChildResource)
        {
            throw new InvalidOperationException($"Resource {resource.ResourceType} is not a child resource");
        }

        var parentType = Utils.GetParentResource(resource.ResourceType);
        var parentTypeUnqualified = Utils.GetParentResource(resource.UnqualifiedResourceType);

        return resource.IsParentTypeAvailable ?
            MarkdownUtils.GetLink(parentTypeUnqualified, $"~/{parentType.ToLowerInvariant()}.md") :
            parentTypeUnqualified;
    }
}