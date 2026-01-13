namespace AddNumbersLambda

open Amazon.Lambda.Core
open Amazon.Lambda.APIGatewayEvents
open System.Text.Json

[<CLIMutable>]
type AddRequest = { a: int; b: int }

[<CLIMutable>]
type AddResponse = { result: int }

[<assembly: LambdaSerializer(typeof<Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer>)>]
()

type Function() =
    member _.AddNumbers(proxyRequest: APIGatewayHttpApiV2ProxyRequest, context: ILambdaContext) : APIGatewayHttpApiV2ProxyResponse =
        
       
        let requestData = JsonSerializer.Deserialize<AddRequest>(proxyRequest.Body)
        
        context.Logger.LogInformation($"Received HTTP {proxyRequest.RequestContext.Http.Method} request")

        let resultObj = { result = requestData.a + requestData.b }

     
        let response = APIGatewayHttpApiV2ProxyResponse()
        response.StatusCode <- 200
        response.Body <- JsonSerializer.Serialize(resultObj)
        
        // Initialize the dictionary and add the header
        let headers = System.Collections.Generic.Dictionary<string, string>()
        headers.Add("Content-Type", "application/json")
        response.Headers <- headers

        response