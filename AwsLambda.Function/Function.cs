using Amazon.Lambda.Core;

namespace AwsLambda.Function;

public class Function
{
    public string FunctionHandler(string input, ILambdaContext context)
    {
        context.Logger.LogInformation($"Received input: {input}");
        return $"Hello from Lambda! Processed: {input}";
    }
}
