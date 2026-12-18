variable "environment" {
  type = string
}

variable "project" {
  type = string
}

variable "region" {
  type = string
}

variable "rg_name" {
  type = string
}

variable "webapp_name" {
  type = string
}

variable "sku_tier" {
  type = string
}

variable "sku_size" {
  type = string
}

variable "repository_name" {
  type = string
}

variable "always_on" {
  type = string
}

variable "aspnet_environment" {
  type = string
}

variable "instrumentation_key" {
  type = string
}

variable "vpn" {
  type = list(string)
}

variable "app_gateway_ip" {
  type = string
}

variable "app_dns_url" {
  type = string
}

variable "docker_registry_server_url" {
  type = string
}

variable "docker_registry_id" {
  type = string
}

variable "create_slot" {
  type = string
}

variable "create_host_binding" {
  type = string
}

variable "keyvault_cert_id" {
  type = string
}

variable "notify_api_key" {
  type = string
}

# SQL Variables
variable "sqlserver_name" {
  type = string
}

variable "sqlserver_rg" {
  type = string
}

variable "db_name_main" {
  type = string
}

variable "sql_admin_username" {
  type = string
}

variable "sql_admin_password" {
  type      = string
  sensitive = true
}

variable "storage_account_name" {
  type      = string
}

variable "recaptcha_site_key" {
  type = string
}

variable "recaptcha_secret_key" {
  type = string
}

variable "backend_subnet_id" {
  type = string
}

variable "calloff_terms_url" {
  type = string
}

variable "webapp_identity" {
  type = object({
    id           = string
    client_id    = string
    principal_id = string
  })
}

variable "keyvault_name" {
  type = string
}

variable "jwt_signing_key_name" {
  type = string
}
