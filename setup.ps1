# setup.ps1
# Executa scripts SQL já existentes (audit_table.sql e triggers.sql) no SQL Server
# Usando autenticação integrada do Windows

$DB_SERVER = "localhost\MSSQLSERVER03"    # ou "localhost\SQLEXPRESS" se for instância express
$DB_NAME   = "GameBlogDB"

Write-Host "===================================="
Write-Host " Executando scripts SQL no banco..."
Write-Host "===================================="

# Executa a criação da tabela de auditoria
sqlcmd -S $DB_SERVER -d $DB_NAME -E -i ".\audit_table.sql"

# Executa as triggers
sqlcmd -S $DB_SERVER -d $DB_NAME -E -i ".\triggers.sql"

Write-Host "===================================="
Write-Host " Scripts executados com sucesso!"
Write-Host "===================================="
