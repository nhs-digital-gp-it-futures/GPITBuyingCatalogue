locals {
  shortenv = replace(var.environment, "-", "")
}

resource "azurerm_resource_group" "keyvault" {
  name           = "${var.project}-${var.environment}-rg-keyvault"
  location       = var.region
  tags = {
    environment  = var.environment,
    architecture = "new"
  }
}

resource "azurerm_management_lock" "keyvault_rg_delete_lock" {
  count      = var.enable_keyvault_rg_delete_lock ? 1 : 0
  name       = "${var.project}-${var.environment}-rg-keyvault-delete-protection"
  scope      = azurerm_resource_group.keyvault.id
  lock_level = "CanNotDelete"
  notes      = "Prevents accidental deletion of the keyvault resource group and its resources."
}

moved {
  from = azurerm_management_lock.keyvault_rg_delete_lock
  to   = azurerm_management_lock.keyvault_rg_delete_lock[0]
}

resource "azurerm_key_vault" "keyvault" {
  name                            = "gpitf-${var.environment}-kv"
  resource_group_name             = azurerm_resource_group.keyvault.name
  location                        = var.region
  tenant_id                       = var.tenant_id
  rbac_authorization_enabled      = "false"
  enabled_for_disk_encryption     = "true"
  sku_name                        = "standard"
  enabled_for_template_deployment = "true"
  purge_protection_enabled        = "true"

  tags = {
    environment  = var.environment,
    architecture = "new"
  }
}