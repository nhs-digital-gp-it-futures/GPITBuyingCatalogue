variable "environment" {
  type = string
}

variable "region" {
  type = string
}

variable "project" {
  type = string
}

variable "database_catalog" {
  type = string
}

variable "primary_vpn" {
  type = list(string)
}

variable "nhsd_network_range" {
  type = string
}

variable "notify_api_key" {
  type = string
}

variable "trud_api_key" {
  type = string
}

variable "trud_item_id" {
  type = string
}

variable "infrastructure_subscription_id" {
  type = string
}

variable "enable_function_app_rg_delete_lock" {
  description = "Whether to create the function app resource group delete lock."
  type        = bool
  default     = false
}