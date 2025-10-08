using Application.DTOs;
using Application.Services;

namespace User_Microservice.Endpoints
{
    public static class UserEndpoint
    {
        public static void MapUserEndpoint(this WebApplication app)
        {
            var userMapGroup = app.MapGroup("/");

            userMapGroup.MapPost("/", CreateUser);
            userMapGroup.MapPost("/login", Login);
            userMapGroup.MapPatch("/reativar/id", ReactivateUser).RequireAuthorization("Administrador");
        }

        public static async Task<IResult> CreateUser(UserDTO userDTO, UserService userService, EmailService emailService)
        {
            await userService.AddUser(userDTO);
            await emailService.SendEmail(userDTO.Email, "Bem-vindo", "Seja bem-vindo ao FIAP Cloud games.");
            return TypedResults.Created();
        }

        public static async Task<IResult> Login(LoginDTO loginDTO, UserService userService)
        {
            LoggedDTO loggedDTO = await userService.Login(loginDTO);
            return TypedResults.Ok(loggedDTO);
        }

        public static async Task<IResult> ReactivateUser(int id, UserService userService)
        {
            await userService.ReactivateUserById(id);
            return TypedResults.NoContent();
        }


    }
}
