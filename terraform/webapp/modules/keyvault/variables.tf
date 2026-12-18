variable "environment" {
  type = string
}

variable "region" {
  type = string
}

variable "tenant_id" {
  type = string
}

variable "principal_id" {
  type = string
}

variable "project" {
  type = string
}

variable "pjtcode" {
  type = string
}

variable "core_env" {
  type = string
}

variable "keyvault_core_id" {
  type = string
}

variable "kv_sqlusername" {
  type = string
}

variable "kv_access_group" {
  type = string
}

variable "log_analytics_workspace_id" {
  type = string
}

variable "core_log_analytics_workspace_id" {
  type = string
}

variable "enable_keyvault_rg_delete_lock" {
  description = "Whether to create the Key Vault resource group delete lock."
  type        = bool
  default     = false
}

variable "web_app_identity" {
  type = string
}
