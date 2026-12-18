resource "azurerm_key_vault_key" "jwt_signing_key" {
  name         = "${var.project}-jwt-signing-key"
  key_vault_id = azurerm_key_vault.keyvault.id
  key_type     = "EC"
  curve        = "P-256"
  key_opts     = ["sign", "verify"]

  tags = {
    environment  = var.environment,
    architecture = "new"
  }

  rotation_policy {
    automatic {
      time_after_creation = "P30D"
    }

    expire_after = "P37D"
    notify_before_expiry = "P7D"
  }

  depends_on = [azurerm_role_assignment.keyvault_pipeline_access]

  lifecycle {
    prevent_destroy = true
  }
}