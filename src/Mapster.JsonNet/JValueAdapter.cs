using Mapster.Adapters;
using Newtonsoft.Json.Linq;
using System.Linq.Expressions;

namespace Mapster.JsonNet
{
    public class JValueAdapter : BaseAdapter
    {
        protected override int Score => -1;
        protected override bool CheckExplicitMapping => false;


        protected override bool CanMap(PreCompileArgument arg)
        {
           return typeof(JValue).IsAssignableFrom(arg.DestinationType)
                    || typeof(JValue).IsAssignableFrom(arg.SourceType);
        }

        protected override Expression CreateBlockExpression(Expression source, Expression destination, CompileArgument arg)
        {
            throw new System.NotImplementedException();

        }

        protected override Expression CreateExpressionBody(Expression source, Expression destination, CompileArgument arg)
        {
            var valueProp = typeof(JValue).GetProperty("Value");
            var getValue = Expression.Property(source, valueProp);
            var nullCheck = Expression.NotEqual(getValue, Expression.Constant(null));

            var transformSource = Expression.Condition(nullCheck, source, Expression.Constant(null, arg.SourceType));

            throw new System.NotImplementedException();
        }

        protected override Expression CreateInlineExpression(Expression source, CompileArgument arg, bool IsRequiredOnly = false)
        {
            throw new System.NotImplementedException();
        }
    }
}
