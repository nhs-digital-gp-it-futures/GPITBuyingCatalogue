variable "environment" {
  type = string
}

variable "region" {
  type = string
}

variable "tenant_id" {
  type = string
}

variable "pjtcode" {
  type = string
}

variable "project" {
  type = string
}

variable "kv_sqlusername" {
  type = string
}

variable "coreurl" {
  type = string
}

variable "certname" {
  type = string
}

variable "primary_vpn" {
  type = list(string)
}

variable "secondary_vpn" {
  type = list(string)
}

variable "nhsd_network_range" {
  type = string
}

variable "kv_access_group" {
  type = string
}

variable "sql_admin_group" {
  type = string
}

variable "app_url" {
  type = string
}

variable "acr_subscription_id" {
  type = string
}

variable "dns_subscription_id" {
  type = string
}

variable "infrastructure_subscription_id" {
  type = string
}

variable "notify_api_key" {
  type = string
}

variable "primary_env" {
  type = string
  default = ""
}

variable "recaptcha_site_key" {
  type = string
}

variable "recaptcha_secret_key" {
  type = string
}

variable "calloff_terms_url" {
  type = string
}

variable "enable_webapp_rg_delete_lock" {
  description = "Whether to create the webapp resource group delete lock."
  type        = bool
  default     = false
}

variable "enable_sql_server_rg_delete_lock" {
  description = "Whether to create the SQL Server resource group delete lock."
  type        = bool
  default     = false
}

variable "enable_storageaccount_rg_delete_lock" {
  description = "Whether to create the storage account resource group delete lock."
  type        = bool
  default     = false
}

variable "enable_app_insights_rg_delete_lock" {
  description = "Whether to create the App Insights resource group delete lock."
  type        = bool
  default     = false
}

variable "enable_virtualnet_rg_delete_lock" {
  description = "Whether to create the virtual network resource group delete lock."
  type        = bool
  default     = false
}

variable "enable_app_gateway_rg_delete_lock" {
  description = "Whether to create the application gateway resource group delete lock."
  type        = bool
  default     = false
}

variable "enable_log_analytics_rg_delete_lock" {
  description = "Whether to create the Log Analytics resource group delete lock."
  type        = bool
  default     = false
}

variable "enable_keyvault_rg_delete_lock" {
  description = "Whether to create the Key Vault resource group delete lock."
  type        = bool
  default     = false
}
