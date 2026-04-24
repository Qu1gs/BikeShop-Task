# Install & Run
## Frontend
```
cd BikeShop.UI
npm install
npm run start
```

## Backend
``` 
cd BikeShop.API
dotnet run --project BikeShop.API.csproj
```
## Tests

Frontend 

*Make sure backend is running* 
``` 
cd BikeShop.UI
npm run test
```

Backend

*Make sure backend is NOT running* 
``` cd BikeShop.API.Tests
dotnet test BikeShop.API.Tests.csproj
```

# Solution
SQLite for a persistent backend. Entity Framework Core for being able to handle concurrent users and remain ACID compliant, database changes are made easier through migrations when working with multiple developers.

I used xUnit and NSubstitute for Backend unit testing and Jasmine and Karma for the Frontend. I also make use of the EF Core In-Memory DB provider for not requiring testing to be completed on the live database.

Following DDD and SOLID principles as best I could. I could see possible improvements to some of the modularity of the components as the application were to be built out. Not much other design choices to include regarding the frontend, the details pages use the bikeId to differentiate the pages.

## Limitations Keep In Mind / Future Improvements 
- Price and weight are both € and Kg respectively. Would be worth considering adding different metric options depending on locale / where the business is operating.

- Images have been made optional, a placeholder would be preferred as well as a dedicated blob storage for allowing the individual adding the bike to upload an image. (Images are presumed to be 300x300px)

- Details page is limited to viewing and adding to favourites. The ability to edit / delete items would provide full CRUD functionality. A bike can also only be removed from favourites from the favourites page.

- The form to add a new bike is very basic, I would expand on this design wise once further functionality needs to be added to it.

- The bike card visible on the details page is built into it, if this was to be used on other pages, would be worth making it a modular component.

- I would expand on the logging and add more robust error handling, utilising cloud technologies to monitor the application in greater detail and ensure that exceptions aren't provided directly back to the user.

- Although UserIds are used for determining which favourite bikes are for which user. There is no other authentication/authorization, this wouldn't yet be ready for production without this added. A default UserId is also added if none is provided, this should reject the request but for this case I have left it as is.

- The API endpoints are hardcoded, these would need to be kept in environment files for production.