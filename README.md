# Crazy Musicians API

A fun ASP.NET Core Web API for managing a collection of crazy musicians with their unique professions and fun facts!

## Features

- Full CRUD operations (Create, Read, Update, Delete)
- Search functionality with query parameters
- Input validation with detailed error messages
- Swagger/OpenAPI documentation
- RESTful API design following conventional routing patterns

## API Endpoints

### GET Endpoints
- `GET /api/musicians` - Get all musicians
- `GET /api/musicians/{id}` - Get musician by ID
- `GET /api/musicians/search?searchTerm={term}` - Search musicians by name, profession, or fun fact
- `GET /api/musicians/profession/{profession}` - Get musicians by profession
- `GET /api/musicians/random` - Get a random musician

### POST Endpoint
- `POST /api/musicians` - Create a new musician

### PUT Endpoint
- `PUT /api/musicians/{id}` - Update a musician completely

### PATCH Endpoint
- `PATCH /api/musicians/{id}` - Partially update a musician

### DELETE Endpoint
- `DELETE /api/musicians/{id}` - Delete a musician

## Running the Application

1. Make sure you have .NET 8.0 SDK installed
2. Navigate to the project directory
3. Run the following commands:

```bash
dotnet restore
dotnet build
dotnet run
```

4. Open your browser and navigate to `https://localhost:7081` or `http://localhost:5000`
5. The Swagger UI will be available at the root URL for testing the API

## Sample Data

The API comes with 10 pre-loaded crazy musicians:

1. **Ahmet Çalgı** - Famous Instrument Player
2. **Zeynep Melodi** - Popular Melody Writer
3. **Cemil Akor** - Crazy Accordionist
4. **Fatma Nota** - Surprise Note Producer
5. **Hasan Ritim** - Rhythm Monster
6. **Elif Armoni** - Harmony Master
7. **Ali Perde** - Curtain Performer
8. **Ayşe Rezonans** - Resonance Expert
9. **Murat Ton** - Tone Enthusiast
10. **Selin Akor** - Chord Magician

## Example API Calls

### Get All Musicians
```
GET /api/musicians
```

### Search Musicians
```
GET /api/musicians/search?searchTerm=rhythm
```

### Create a New Musician
```
POST /api/musicians
Content-Type: application/json

{
  "name": "John Drummer",
  "profession": "Beat Master",
  "funFact": "Can play drums with his feet while eating pizza"
}
```

### Update a Musician
```
PUT /api/musicians/1
Content-Type: application/json

{
  "name": "Updated Name",
  "profession": "Updated Profession", 
  "funFact": "Updated fun fact"
}
```

### Partially Update a Musician
```
PATCH /api/musicians/1
Content-Type: application/json

{
  "funFact": "New fun fact only"
}
```

## Validation

All endpoints include proper input validation:
- Name: Required, max 100 characters
- Profession: Required, max 100 characters  
- Fun Fact: Required, max 500 characters

Invalid requests will return detailed error messages with HTTP 400 Bad Request status.
