using PetAdoption.Demo;

var app = await DemoApplication.BuildAsync(WebApplication.CreateBuilder(args));
await app.RunAsync();
