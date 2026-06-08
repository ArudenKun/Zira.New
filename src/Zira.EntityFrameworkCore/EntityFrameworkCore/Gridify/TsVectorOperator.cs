using System.Linq.Expressions;
using Gridify.Syntax;
using Microsoft.EntityFrameworkCore;
using NpgsqlTypes;

namespace Zira.EntityFrameworkCore.Gridify;

internal class TsVectorOperator : IGridifyOperator
{
    public string GetOperator() => "#=*";

    public Expression<OperatorParameter> OperatorHandler() =>
        (prop, value) =>
            ((NpgsqlTsVector)prop).Matches(
                EF.Functions.PhraseToTsQuery(value.ToString() ?? string.Empty)
            );
}
