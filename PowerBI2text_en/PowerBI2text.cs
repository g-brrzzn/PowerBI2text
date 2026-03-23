var output = new System.Text.StringBuilder();

output.AppendLine("POWER BI MODEL — SEMANTIC EXPORT");
output.AppendLine("==================================================");
output.AppendLine();

foreach (var table in Model.Tables)
{
    bool isFact = table.Name.ToLower().StartsWith("fact");
    string tableType = isFact ? "FACT" : "DIMENSION";

    output.AppendLine("TABLE: " + table.Name + " (" + tableType + ")");

    foreach (var column in table.Columns)
    {
        string dataType = column.DataType.ToString();
        string role = "ATTRIBUTE";

        if (column.Name.StartsWith("amt_") || column.Name.StartsWith("val_") || dataType == "Double" || dataType == "Decimal")
            role = "METRIC";
        else if (column.Name.StartsWith("id_") || column.Name.StartsWith("cd_") || column.Name.StartsWith("nk_"))
            role = "KEY";
        else if (column.Name.StartsWith("desc_") || column.Name.StartsWith("nm_"))
            role = "DESCRIPTION";
        else if (column.Name.StartsWith("is_") || column.Name.StartsWith("flg_"))
            role = "RULE / FLAG";

        output.AppendLine(
            "  • " + column.Name +
            " | Type: " + dataType +
            " | Analytical Role: " + role
        );
    }

    output.AppendLine();
}

output.AppendLine("RELATIONSHIPS:");
foreach (var rel in Model.Relationships)
{
    string cardinality =
        rel.FromCardinality == RelationshipEndCardinality.Many
            ? "N:1"
            : "1:1";

    string direction =
        rel.CrossFilteringBehavior == CrossFilteringBehavior.BothDirections
            ? "Both"
            : "Single";

    string active = rel.IsActive ? "Active" : "Inactive";

    output.AppendLine(
        "- " +
        rel.FromTable.Name + "." + rel.FromColumn.Name +
        " → " +
        rel.ToTable.Name + "." + rel.ToColumn.Name +
        " (" + cardinality + ", " + direction + ", " + active + ")"
    );
}

output.AppendLine();
output.AppendLine("==================================================");
output.AppendLine("NOTE: Analytical roles were inferred heuristically.");
output.AppendLine("==================================================");

System.Windows.Forms.Clipboard.SetText(output.ToString());
Info("SEMANTIC model copied to clipboard.\nPaste with Ctrl+V.");