namespace AddNumbersLambda

open Amazon.Lambda.Core


[<CLIMutable>]
type AddRequest = { a: int; b: int }

[<CLIMutable>]
type AddResponse = { result: int }


[<assembly: LambdaSerializer(typeof<Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer>)>]
()

type Function() =
    
    member _.AddNumbers(request: AddRequest, context: ILambdaContext) : AddResponse =
        context.Logger.LogInformation($"Adding {request.a} + {request.b}")
        { result = request.a + request.b }