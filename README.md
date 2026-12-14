# Penny Pilot API

This is the backend project for an expense tracking app built using ASP.NET Core.

## Tech/Tool uses

So for the start, I am using the basic tooling for any ASP.NET project.

| Name           | Usage                                 |
| -------------- | ------------------------------------- |
| `EntityCore.*` | For all things ORM                    |
| `AspNet.*`     | For all things Web Api and MVC        |
| `Scalar`       | For all API Testing and Documentation |

## How to run

First of all, clone the repo using the following command.

```sh
git clone https://github.com/dev-murphy/PennyPilotApi.git
```

Once completed, navigate into the root of the folder.

```sh
cd PennyPilotApi
```

Then install any dependencies for the API.

```sh
dotnet restore
```

### Setting up envs

After installing all dependencies, you need to set two importarnt env value. One for the connection string, if you are familar with .NET/ASP.NET you can make it whatever database you want. But I am personally using PostgreSQL. The second is the secret used for generating JWT tokens.

Please use the following commands to set those secrets for your local development, replace <value> with actual content.

```sh
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection_string>"
dotnet user-secrets set "Jwt:Key" "<random_64_byte_string>"

# Admin Creds
dotnet user-secrets set "SeedAdmin:Email" "<admin_email>"
dotnet user-secrets set "SeedAdmin:Password" "<admin_password>"
```

### Database Migrations & Seeding

Additionally, I've some migrations and seeders in this project. The seeder will run as you run the project but you'll have to manually run the migration using the following command. You need to have EntityFramework installed globally to run the following commands.

```sh
# Installing EF tools
dotnet tool install --global dotnet-ef

# Run migrations
dotnet ef database update
```

### Build the project

```sh
dotnet build
```

### Run the project

```sh
dotnet run
# or dotnet run --watch
```

Once the the app is running, it will be on `http://localhost:5006`. To see the API documentation, please go to `http://localhost:5006/scalar`.
