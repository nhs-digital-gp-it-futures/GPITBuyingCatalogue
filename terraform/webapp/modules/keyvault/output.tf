output "sqladminusername" {
  description = "SQL Primary Username"
  value = azurerm_key_vault_secret.sqladminusername.value
}

output "sqladminpassword" {
  description = "SQL Primary Password"
  value = azurerm_key_vault_secret.sqladminpassword.value
  sensitive = true
}

output "keyvault_id" {
  description = "KeyVault instance ID"
  value = azurerm_key_vault.keyvault.id
}

output "keyvault_name" {
  value = azurerm_key_vault.keyvault.name
}

output "jwt_signing_key_name" {
  value = azurerm_key_vault_key.jwt_signing_key.name
}