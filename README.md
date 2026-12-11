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
