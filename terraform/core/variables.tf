variable "domain_name" {
  type = string
}

variable "project" {
  type = string
}

variable "environment" {
  type    = string
  default = "dynamic"
}

variable "subscription_id" {
  type      = string
  sensitive = true
}

variable "enable_general_rg_delete_lock" {
  description = "Whether to create the core resource group delete lock."
  type        = bool
  default     = false
}
