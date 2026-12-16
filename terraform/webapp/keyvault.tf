module "keyvault" {
  source = "./modules/keyvault"

  count = 1

  environment                     = var.environment
  region                          = var.region
  tenant_id                       = var.tenant_id
  principal_id                    = azurerm_user_assigned_identity.managed_id.principal_id
  project                         = var.project
  pjtcode                         = var.pjtcode
  core_env                        = local.core_env
  keyvault_core_id                = data.azurerm_key_vault.keyvault_core.id
  kv_sqlusername                  = var.kv_sqlusername
  kv_access_group                 = var.kv_access_group
  enable_keyvault_rg_delete_lock  = var.enable_keyvault_rg_delete_lock
  log_analytics_workspace_id      = azurerm_log_analytics_workspace.log_analytics.id
  web_app_identity                = azurerm_user_assigned_identity.web_app_identity.principal_id
  core_log_analytics_workspace_id = (
    local.core_env != "dev"
    ? azurerm_log_analytics_workspace.core_keyvault[0].id
    : data.azurerm_log_analytics_workspace.log_analytics[0].id
  )
}
