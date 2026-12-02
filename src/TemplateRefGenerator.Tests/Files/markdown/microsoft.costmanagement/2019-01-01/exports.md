---
title: Microsoft.CostManagement/exports 2019-01-01
description: Azure Microsoft.CostManagement/exports syntax and properties to use in Azure Resource Manager templates for deploying the resource. API version 2019-01-01
zone_pivot_groups: deployment-languages-reference
ms.service: azure-resource-manager
ms.topic: reference
---
# Microsoft.CostManagement exports 2019-01-01

> [!div class="op_single_selector" title1="API Versions:"]
> - [Latest](../exports.md)
> - [2025-03-01](../2025-03-01/exports.md)
> - [2024-10-01-preview](../2024-10-01-preview/exports.md)
> - [2024-08-01](../2024-08-01/exports.md)
> - [2023-11-01](../2023-11-01/exports.md)
> - [2023-09-01](../2023-09-01/exports.md)
> - [2023-08-01](../2023-08-01/exports.md)
> - [2023-07-01-preview](../2023-07-01-preview/exports.md)
> - [2023-04-01-preview](../2023-04-01-preview/exports.md)
> - [2023-03-01](../2023-03-01/exports.md)
> - [2022-10-01](../2022-10-01/exports.md)
> - [2021-10-01](../2021-10-01/exports.md)
> - [2021-01-01](../2021-01-01/exports.md)
> - [2020-12-01-preview](../2020-12-01-preview/exports.md)
> - [2020-06-01](../2020-06-01/exports.md)
> - [2019-11-01](../2019-11-01/exports.md)
> - [2019-10-01](../2019-10-01/exports.md)
> - [2019-09-01](../2019-09-01/exports.md)
> - [2019-01-01](../2019-01-01/exports.md)


::: zone pivot="deployment-language-bicep"

## Bicep resource definition

The exports resource type can be deployed with operations that target: 

* **Tenant** - See [tenant deployment commands](/azure/azure-resource-manager/bicep/deploy-to-tenant)* **Management groups** - See [management group deployment commands](/azure/azure-resource-manager/bicep/deploy-to-management-group)* **Subscription** - See [subscription deployment commands](/azure/azure-resource-manager/bicep/deploy-to-subscription)* **Resource groups** - See [resource group deployment commands](/azure/azure-resource-manager/bicep/deploy-to-resource-group)

For a list of changed properties in each API version, see [change log](~/microsoft.costmanagement/change-log/exports.md).


## Resource format

To create a Microsoft.CostManagement/exports resource, add the following Bicep to your template.

```bicep
resource symbolicname 'Microsoft.CostManagement/exports@2019-01-01' = {
  scope: resourceSymbolicName or scope
  name: 'string'
  properties: {
    definition: {
      dataset: {
        aggregation: {
          {customized property}: {
            function: 'string'
            name: 'string'
          }
        }
        configuration: {
          columns: [
            'string'
          ]
        }
        filter: {
          and: [
            ...
          ]
          dimension: {
            name: 'string'
            operator: 'string'
            values: [
              'string'
            ]
          }
          not: ...
          or: [
            ...
          ]
          tag: {
            name: 'string'
            operator: 'string'
            values: [
              'string'
            ]
          }
        }
        granularity: 'string'
        grouping: [
          {
            name: 'string'
            type: 'string'
          }
        ]
        sorting: [
          {
            name: 'string'
            querySortingDirection: 'string'
          }
        ]
      }
      timeframe: 'string'
      timePeriod: {
        from: 'string'
        to: 'string'
      }
      type: 'string'
    }
    deliveryInfo: {
      destination: {
        container: 'string'
        resourceId: 'string'
        rootFolderPath: 'string'
      }
    }
    format: 'string'
    schedule: {
      recurrence: 'string'
      recurrencePeriod: {
        from: 'string'
        to: 'string'
      }
      status: 'string'
    }
  }
}
```
## Property Values
### Microsoft.CostManagement/exports

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | Yes | The resource name | `string` |
| properties | No | The properties of the export. | [`ExportProperties`](#exportproperties) |
| scope | No | Use when creating a resource at a scope that is different than the deployment scope. | Set this property to the symbolic name of a resource to apply the [extension resource](/azure/azure-resource-manager/bicep/scope-extension-resources). |

### ExportDeliveryDestination

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| container | Yes | The name of the container where exports will be uploaded. | `string` |
| resourceId | Yes | The resource id of the storage account where exports will be delivered. | `string` |
| rootFolderPath | No | The name of the directory where exports will be uploaded. | `string` |

### ExportDeliveryInfo

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| destination | Yes | Has destination for the export being delivered. | [`ExportDeliveryDestination`](#exportdeliverydestination) |

### ExportProperties

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| definition | Yes | Has definition for the export. | [`QueryDefinition`](#querydefinition) |
| deliveryInfo | Yes | Has delivery information for the export. | [`ExportDeliveryInfo`](#exportdeliveryinfo) |
| format | No | The format of the export being delivered. | `'Csv'` |
| schedule | No | Has schedule information for the export. | [`ExportSchedule`](#exportschedule) |

### ExportRecurrencePeriod

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| from | Yes | The start date of recurrence. | `string` |
| to | No | The end date of recurrence. | `string` |

### ExportSchedule

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| recurrence | Yes | The schedule recurrence. | `'Annually'`, `'Daily'`, `'Monthly'`, `'Weekly'` |
| recurrencePeriod | No | Has start and end date of the recurrence. The start date must be in future. If present, the end date must be greater than start date. | [`ExportRecurrencePeriod`](#exportrecurrenceperiod) |
| status | No | The status of the schedule. Whether active or not. If inactive, the export's scheduled execution is paused. | `'Active'`, `'Inactive'` |

### QueryAggregation

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| function | Yes | The name of the aggregation function to use. | `'Sum'` |
| name | Yes | The name of the column to aggregate. | `string` |

### QueryComparisonExpression

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | Yes | The name of the column to use in comparison. | `string` |
| operator | Yes | The operator to use for comparison. | `'In'` |
| values | Yes | Array of values to use for comparison | `string[]` |

### QueryDataset

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| aggregation | No | Dictionary of aggregation expression to use in the query. The key of each item in the dictionary is the alias for the aggregated column. Query can have up to 2 aggregation clauses. | [`QueryDatasetAggregation`](#querydatasetaggregation) |
| configuration | No | Has configuration information for the data in the export. The configuration will be ignored if aggregation and grouping are provided. | [`QueryDatasetConfiguration`](#querydatasetconfiguration) |
| filter | No | The filter expression to use in the query. Please reference our Query API REST documentation for how to properly format the filter. | [`QueryFilter`](#queryfilter) |
| granularity | No | The granularity of rows in the query. | `'Daily'`, `'Hourly'` |
| grouping | No | Array of group by expression to use in the query. Query can have up to 2 group by clauses. | [`QueryGrouping[]`](#querygrouping) |
| sorting | No | Array of sorting by columns in query. | [`QuerySortingConfiguration[]`](#querysortingconfiguration) |

### QueryDatasetAggregation

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |

### QueryDatasetConfiguration

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| columns | No | Array of column names to be included in the query. Any valid query column name is allowed. If not provided, then query includes all columns. | `string[]` |

### QueryDefinition

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| timeframe | Yes | The time frame for pulling data for the query. If custom, then a specific time period must be provided. | `'BillingMonthToDate'`, `'Custom'`, `'MonthToDate'`, `'TheLastBillingMonth'`, `'TheLastMonth'`, `'TheLastWeek'`, `'TheLastYear'`, `'WeekToDate'`, `'YearToDate'` |
| type | Yes | The type of the query. | `'Usage'` |
| dataset | No | Has definition for data in this query. | [`QueryDataset`](#querydataset) |
| timePeriod | No | Has time period for pulling data for the query. | [`QueryTimePeriod`](#querytimeperiod) |

### QueryFilter

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| and | No | The logical "AND" expression. Must have at least 2 items. | [`QueryFilter[]`](#queryfilter) |
| dimension | No | Has comparison expression for a dimension | [`QueryComparisonExpression`](#querycomparisonexpression) |
| not | No | The logical "NOT" expression. | [`QueryFilter`](#queryfilter) |
| or | No | The logical "OR" expression. Must have at least 2 items. | [`QueryFilter[]`](#queryfilter) |
| tag | No | Has comparison expression for a tag | [`QueryComparisonExpression`](#querycomparisonexpression) |

### QueryGrouping

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | Yes | The name of the column to group. | `string` |
| type | Yes | Has type of the column to group. | `'Dimension'`, `'Tag'` |

### QuerySortingConfiguration

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | No | The name of the column to use in sorting. | `string` |
| querySortingDirection | No | The sorting direction | `'Ascending'`, `'Descending'` |

### QueryTimePeriod

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| from | Yes | The start date to pull data from. | `string` |
| to | Yes | The end date to pull data to. | `string` |


::: zone-end

::: zone pivot="deployment-language-arm-template"

## ARM template resource definition

The exports resource type can be deployed with operations that target: 

* **Tenant** - See [tenant deployment commands](/azure/azure-resource-manager/templates/deploy-to-tenant)* **Management groups** - See [management group deployment commands](/azure/azure-resource-manager/templates/deploy-to-management-group)* **Subscription** - See [subscription deployment commands](/azure/azure-resource-manager/templates/deploy-to-subscription)* **Resource groups** - See [resource group deployment commands](/azure/azure-resource-manager/templates/deploy-to-resource-group)
For a list of changed properties in each API version, see [change log](~/microsoft.costmanagement/change-log/exports.md).

## Usage Examples

## Resource format

To create a Microsoft.CostManagement/exports resource, add the following JSON to your template.

```json
{
  "type": "Microsoft.CostManagement/exports",
  "apiVersion": "2019-01-01",
  "name": "string",
  "properties": {
    "definition": {
      "dataset": {
        "aggregation": {
          "{customized property}": {
            "function": "string",
            "name": "string"
          }
        },
        "configuration": {
          "columns": [ "string" ]
        },
        "filter": {
          "and": [
            ...
          ],
          "dimension": {
            "name": "string",
            "operator": "string",
            "values": [ "string" ]
          },
          "not": ...,
          "or": [
            ...
          ],
          "tag": {
            "name": "string",
            "operator": "string",
            "values": [ "string" ]
          }
        },
        "granularity": "string",
        "grouping": [
          {
            "name": "string",
            "type": "string"
          }
        ],
        "sorting": [
          {
            "name": "string",
            "querySortingDirection": "string"
          }
        ]
      },
      "timeframe": "string",
      "timePeriod": {
        "from": "string",
        "to": "string"
      },
      "type": "string"
    },
    "deliveryInfo": {
      "destination": {
        "container": "string",
        "resourceId": "string",
        "rootFolderPath": "string"
      }
    },
    "format": "string",
    "schedule": {
      "recurrence": "string",
      "recurrencePeriod": {
        "from": "string",
        "to": "string"
      },
      "status": "string"
    }
  }
}
```
## Property Values
### Microsoft.CostManagement/exports

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| apiVersion | Yes | The api version | `'2019-01-01'` |
| name | Yes | The resource name | `string` |
| type | Yes | The resource type | `'Microsoft.CostManagement/exports'` |
| properties | No | The properties of the export. | [`ExportProperties`](#exportproperties-1) |

### ExportDeliveryDestination

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| container | Yes | The name of the container where exports will be uploaded. | `string` |
| resourceId | Yes | The resource id of the storage account where exports will be delivered. | `string` |
| rootFolderPath | No | The name of the directory where exports will be uploaded. | `string` |

### ExportDeliveryInfo

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| destination | Yes | Has destination for the export being delivered. | [`ExportDeliveryDestination`](#exportdeliverydestination-1) |

### ExportProperties

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| definition | Yes | Has definition for the export. | [`QueryDefinition`](#querydefinition-1) |
| deliveryInfo | Yes | Has delivery information for the export. | [`ExportDeliveryInfo`](#exportdeliveryinfo-1) |
| format | No | The format of the export being delivered. | `'Csv'` |
| schedule | No | Has schedule information for the export. | [`ExportSchedule`](#exportschedule-1) |

### ExportRecurrencePeriod

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| from | Yes | The start date of recurrence. | `string` |
| to | No | The end date of recurrence. | `string` |

### ExportSchedule

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| recurrence | Yes | The schedule recurrence. | `'Annually'`, `'Daily'`, `'Monthly'`, `'Weekly'` |
| recurrencePeriod | No | Has start and end date of the recurrence. The start date must be in future. If present, the end date must be greater than start date. | [`ExportRecurrencePeriod`](#exportrecurrenceperiod-1) |
| status | No | The status of the schedule. Whether active or not. If inactive, the export's scheduled execution is paused. | `'Active'`, `'Inactive'` |

### QueryAggregation

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| function | Yes | The name of the aggregation function to use. | `'Sum'` |
| name | Yes | The name of the column to aggregate. | `string` |

### QueryComparisonExpression

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | Yes | The name of the column to use in comparison. | `string` |
| operator | Yes | The operator to use for comparison. | `'In'` |
| values | Yes | Array of values to use for comparison | `string[]` |

### QueryDataset

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| aggregation | No | Dictionary of aggregation expression to use in the query. The key of each item in the dictionary is the alias for the aggregated column. Query can have up to 2 aggregation clauses. | [`QueryDatasetAggregation`](#querydatasetaggregation-1) |
| configuration | No | Has configuration information for the data in the export. The configuration will be ignored if aggregation and grouping are provided. | [`QueryDatasetConfiguration`](#querydatasetconfiguration-1) |
| filter | No | The filter expression to use in the query. Please reference our Query API REST documentation for how to properly format the filter. | [`QueryFilter`](#queryfilter-1) |
| granularity | No | The granularity of rows in the query. | `'Daily'`, `'Hourly'` |
| grouping | No | Array of group by expression to use in the query. Query can have up to 2 group by clauses. | [`QueryGrouping[]`](#querygrouping-1) |
| sorting | No | Array of sorting by columns in query. | [`QuerySortingConfiguration[]`](#querysortingconfiguration-1) |

### QueryDatasetAggregation

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |

### QueryDatasetConfiguration

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| columns | No | Array of column names to be included in the query. Any valid query column name is allowed. If not provided, then query includes all columns. | `string[]` |

### QueryDefinition

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| timeframe | Yes | The time frame for pulling data for the query. If custom, then a specific time period must be provided. | `'BillingMonthToDate'`, `'Custom'`, `'MonthToDate'`, `'TheLastBillingMonth'`, `'TheLastMonth'`, `'TheLastWeek'`, `'TheLastYear'`, `'WeekToDate'`, `'YearToDate'` |
| type | Yes | The type of the query. | `'Usage'` |
| dataset | No | Has definition for data in this query. | [`QueryDataset`](#querydataset-1) |
| timePeriod | No | Has time period for pulling data for the query. | [`QueryTimePeriod`](#querytimeperiod-1) |

### QueryFilter

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| and | No | The logical "AND" expression. Must have at least 2 items. | [`QueryFilter[]`](#queryfilter-1) |
| dimension | No | Has comparison expression for a dimension | [`QueryComparisonExpression`](#querycomparisonexpression-1) |
| not | No | The logical "NOT" expression. | [`QueryFilter`](#queryfilter-1) |
| or | No | The logical "OR" expression. Must have at least 2 items. | [`QueryFilter[]`](#queryfilter-1) |
| tag | No | Has comparison expression for a tag | [`QueryComparisonExpression`](#querycomparisonexpression-1) |

### QueryGrouping

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | Yes | The name of the column to group. | `string` |
| type | Yes | Has type of the column to group. | `'Dimension'`, `'Tag'` |

### QuerySortingConfiguration

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | No | The name of the column to use in sorting. | `string` |
| querySortingDirection | No | The sorting direction | `'Ascending'`, `'Descending'` |

### QueryTimePeriod

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| from | Yes | The start date to pull data from. | `string` |
| to | Yes | The end date to pull data to. | `string` |


::: zone-end

::: zone pivot="deployment-language-terraform"

## Terraform (AzAPI provider) resource definition

The exports resource type can be deployed with operations that target: 

* **Tenant*** **Management groups*** **Subscription*** **Resource groups**
For a list of changed properties in each API version, see [change log](~/microsoft.costmanagement/change-log/exports.md).

## Usage Examples
### Terraform Samples

A basic example of deploying Azure Cost Management Export.

> [!NOTE]
> This sample uses API version `2023-08-01`, but this page documents API version `2019-01-01`. Some properties might differ between versions.

```terraform
terraform {
  required_providers {
    azapi = {
      source = "Azure/azapi"
    }
  }
}

provider "azapi" {
  skip_provider_registration = false
}

variable "resource_name" {
  type    = string
  default = "acctest0001"
}

variable "location" {
  type    = string
  default = "westus"
}

resource "azapi_resource" "resourceGroup" {
  type     = "Microsoft.Resources/resourceGroups@2020-06-01"
  name     = var.resource_name
  location = var.location
}

resource "azapi_resource" "storageAccount" {
  type      = "Microsoft.Storage/storageAccounts@2023-05-01"
  parent_id = azapi_resource.resourceGroup.id
  name      = var.resource_name
  location  = var.location
  body = {
    kind = "StorageV2"
    properties = {
      accessTier                   = "Hot"
      allowBlobPublicAccess        = false
      allowCrossTenantReplication  = false
      allowSharedKeyAccess         = true
      defaultToOAuthAuthentication = false
      dnsEndpointType              = "Standard"
      encryption = {
        keySource = "Microsoft.Storage"
        services = {
          blob = {
            enabled = true
            keyType = "Account"
          }
          file = {
            enabled = true
            keyType = "Account"
          }
        }
      }
      isHnsEnabled       = false
      isLocalUserEnabled = true
      isNfsV3Enabled     = false
      isSftpEnabled      = false
      minimumTlsVersion  = "TLS1_2"
      networkAcls = {
        bypass              = "AzureServices"
        defaultAction       = "Allow"
        ipRules             = []
        resourceAccessRules = []
        virtualNetworkRules = []
      }
      publicNetworkAccess      = "Enabled"
      supportsHttpsTrafficOnly = true
    }
    sku = {
      name = "Standard_LRS"
    }
  }
}

resource "azapi_resource" "export" {
  type      = "Microsoft.CostManagement/exports@2023-08-01"
  parent_id = azapi_resource.resourceGroup.id
  name      = var.resource_name
  body = {
    properties = {
      definition = {
        timeframe = "TheLastMonth"
        type      = "Usage"
        dataSet = {
          granularity = "Daily"
        }
      }
      deliveryInfo = {
        destination = {
          container      = "exports"
          resourceId     = azapi_resource.storageAccount.id
          rootFolderPath = "ad-hoc"
        }
      }
      format = "Csv"
      schedule = {
        recurrence = "Monthly"
        recurrencePeriod = {
          from = timeadd(timestamp(), "24h")
          to   = timeadd(timestamp(), "744h")
        }
        status = "Active"
      }
    }
  }
}
```

## Resource format

To create a Microsoft.CostManagement/exports resource, add the following Terraform to your template.

```terraform
resource "azapi_resource" "symbolicname" {
  type = "Microsoft.CostManagement/exports@2019-01-01"
  name = "string"
  parent_id = "string"
  body = {
    properties = {
      definition = {
        dataset = {
          aggregation = {
            {customized property} = {
              function = "string"
              name = "string"
            }
          }
          configuration = {
            columns = [
              "string"
            ]
          }
          filter = {
            and = [
              ...
            ]
            dimension = {
              name = "string"
              operator = "string"
              values = [
                "string"
              ]
            }
            not = ...
            or = [
              ...
            ]
            tag = {
              name = "string"
              operator = "string"
              values = [
                "string"
              ]
            }
          }
          granularity = "string"
          grouping = [
            {
              name = "string"
              type = "string"
            }
          ]
          sorting = [
            {
              name = "string"
              querySortingDirection = "string"
            }
          ]
        }
        timeframe = "string"
        timePeriod = {
          from = "string"
          to = "string"
        }
        type = "string"
      }
      deliveryInfo = {
        destination = {
          container = "string"
          resourceId = "string"
          rootFolderPath = "string"
        }
      }
      format = "string"
      schedule = {
        recurrence = "string"
        recurrencePeriod = {
          from = "string"
          to = "string"
        }
        status = "string"
      }
    }
  }
}
```
## Property Values
### Microsoft.CostManagement/exports

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | Yes | The resource name | `string` |
| parent_id | Yes | The ID of the resource to apply this extension resource to. | `string` |
| type | Yes | The resource type | `"Microsoft.CostManagement/exports@2019-01-01"` |
| properties | No | The properties of the export. | [`ExportProperties`](#exportproperties-2) |

### ExportDeliveryDestination

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| container | Yes | The name of the container where exports will be uploaded. | `string` |
| resourceId | Yes | The resource id of the storage account where exports will be delivered. | `string` |
| rootFolderPath | No | The name of the directory where exports will be uploaded. | `string` |

### ExportDeliveryInfo

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| destination | Yes | Has destination for the export being delivered. | [`ExportDeliveryDestination`](#exportdeliverydestination-2) |

### ExportProperties

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| definition | Yes | Has definition for the export. | [`QueryDefinition`](#querydefinition-2) |
| deliveryInfo | Yes | Has delivery information for the export. | [`ExportDeliveryInfo`](#exportdeliveryinfo-2) |
| format | No | The format of the export being delivered. | `'Csv'` |
| schedule | No | Has schedule information for the export. | [`ExportSchedule`](#exportschedule-2) |

### ExportRecurrencePeriod

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| from | Yes | The start date of recurrence. | `string` |
| to | No | The end date of recurrence. | `string` |

### ExportSchedule

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| recurrence | Yes | The schedule recurrence. | `'Annually'`, `'Daily'`, `'Monthly'`, `'Weekly'` |
| recurrencePeriod | No | Has start and end date of the recurrence. The start date must be in future. If present, the end date must be greater than start date. | [`ExportRecurrencePeriod`](#exportrecurrenceperiod-2) |
| status | No | The status of the schedule. Whether active or not. If inactive, the export's scheduled execution is paused. | `'Active'`, `'Inactive'` |

### QueryAggregation

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| function | Yes | The name of the aggregation function to use. | `'Sum'` |
| name | Yes | The name of the column to aggregate. | `string` |

### QueryComparisonExpression

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | Yes | The name of the column to use in comparison. | `string` |
| operator | Yes | The operator to use for comparison. | `'In'` |
| values | Yes | Array of values to use for comparison | `string[]` |

### QueryDataset

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| aggregation | No | Dictionary of aggregation expression to use in the query. The key of each item in the dictionary is the alias for the aggregated column. Query can have up to 2 aggregation clauses. | [`QueryDatasetAggregation`](#querydatasetaggregation-2) |
| configuration | No | Has configuration information for the data in the export. The configuration will be ignored if aggregation and grouping are provided. | [`QueryDatasetConfiguration`](#querydatasetconfiguration-2) |
| filter | No | The filter expression to use in the query. Please reference our Query API REST documentation for how to properly format the filter. | [`QueryFilter`](#queryfilter-2) |
| granularity | No | The granularity of rows in the query. | `'Daily'`, `'Hourly'` |
| grouping | No | Array of group by expression to use in the query. Query can have up to 2 group by clauses. | [`QueryGrouping[]`](#querygrouping-2) |
| sorting | No | Array of sorting by columns in query. | [`QuerySortingConfiguration[]`](#querysortingconfiguration-2) |

### QueryDatasetAggregation

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |

### QueryDatasetConfiguration

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| columns | No | Array of column names to be included in the query. Any valid query column name is allowed. If not provided, then query includes all columns. | `string[]` |

### QueryDefinition

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| timeframe | Yes | The time frame for pulling data for the query. If custom, then a specific time period must be provided. | `'BillingMonthToDate'`, `'Custom'`, `'MonthToDate'`, `'TheLastBillingMonth'`, `'TheLastMonth'`, `'TheLastWeek'`, `'TheLastYear'`, `'WeekToDate'`, `'YearToDate'` |
| type | Yes | The type of the query. | `'Usage'` |
| dataset | No | Has definition for data in this query. | [`QueryDataset`](#querydataset-2) |
| timePeriod | No | Has time period for pulling data for the query. | [`QueryTimePeriod`](#querytimeperiod-2) |

### QueryFilter

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| and | No | The logical "AND" expression. Must have at least 2 items. | [`QueryFilter[]`](#queryfilter-2) |
| dimension | No | Has comparison expression for a dimension | [`QueryComparisonExpression`](#querycomparisonexpression-2) |
| not | No | The logical "NOT" expression. | [`QueryFilter`](#queryfilter-2) |
| or | No | The logical "OR" expression. Must have at least 2 items. | [`QueryFilter[]`](#queryfilter-2) |
| tag | No | Has comparison expression for a tag | [`QueryComparisonExpression`](#querycomparisonexpression-2) |

### QueryGrouping

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | Yes | The name of the column to group. | `string` |
| type | Yes | Has type of the column to group. | `'Dimension'`, `'Tag'` |

### QuerySortingConfiguration

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| name | No | The name of the column to use in sorting. | `string` |
| querySortingDirection | No | The sorting direction | `'Ascending'`, `'Descending'` |

### QueryTimePeriod

| Name | Required | Description | Value |
| ---- | -------- | ----------- | ----- |
| from | Yes | The start date to pull data from. | `string` |
| to | Yes | The end date to pull data to. | `string` |


::: zone-end
