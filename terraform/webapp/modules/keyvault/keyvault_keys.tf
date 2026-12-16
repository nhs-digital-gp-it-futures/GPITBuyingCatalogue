resource "azurerm_key_vault_key" "jwt_signing_key" {
  name         = "${var.project}-jwt-signing-key"
  key_vault_id = azurerm_key_vault.keyvault.id
  key_type     = "RSA"
  key_size     = 3072
  key_opts     = ["sign", "verify"]

  tags = {
    environment  = var.environment,
    architecture = "new"
  }

  depends_on = [azurerm_role_assignment.keyvault_pipeline_access]

  lifecycle {
    prevent_destroy = true
  }
}