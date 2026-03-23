var output = new System.Text.StringBuilder();

output.AppendLine("MODELO POWER BI — EXPORTAÇÃO SEMÂNTICA");
output.AppendLine("==================================================");
output.AppendLine();

foreach (var table in Model.Tables)
{
    bool isFact = table.Name.ToLower().StartsWith("fato");
    string tableType = isFact ? "FATO" : "DIMENSÃO";

    output.AppendLine("TABELA: " + table.Name + " (" + tableType + ")");

    foreach (var column in table.Columns)
    {
        string dataType = column.DataType.ToString();
        string role = "ATRIBUTO";

        if (column.Name.StartsWith("vl_") || dataType == "Double" || dataType == "Decimal")
            role = "MÉTRICA";
        else if (column.Name.StartsWith("cd_") || column.Name.StartsWith("nk_"))
            role = "CHAVE";
        else if (column.Name.StartsWith("dc_"))
            role = "DESCRIÇÃO";
        else if (column.Name.StartsWith("fl_"))
            role = "REGRA / FLAG";

        output.AppendLine(
            "  • " + column.Name +
            " | Tipo: " + dataType +
            " | Papel Analítico: " + role
        );
    }

    output.AppendLine();
}

output.AppendLine("RELACIONAMENTOS:");
foreach (var rel in Model.Relationships)
{
    string cardinalidade =
        rel.FromCardinality == RelationshipEndCardinality.Many
            ? "N:1"
            : "1:1";

    string direcao =
        rel.CrossFilteringBehavior == CrossFilteringBehavior.BothDirections
            ? "Both"
            : "Single";

    string ativo = rel.IsActive ? "Ativo" : "Inativo";

    output.AppendLine(
        "- " +
        rel.FromTable.Name + "." + rel.FromColumn.Name +
        " → " +
        rel.ToTable.Name + "." + rel.ToColumn.Name +
        " (" + cardinalidade + ", " + direcao + ", " + ativo + ")"
    );
}

output.AppendLine();
output.AppendLine("==================================================");
output.AppendLine("OBS: Papéis analíticos foram inferidos por heurística.");
output.AppendLine("==================================================");

System.Windows.Forms.Clipboard.SetText(output.ToString());
Info("Modelo SEMÂNTICO copiado para o clipboard.\nCole com Ctrl+V.");