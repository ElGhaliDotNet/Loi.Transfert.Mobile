using LoiTransfert.Dtos;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Security.Claims;

namespace LoiTransfert.AuthState;

public class CustomAuthProvider : AuthenticationStateProvider
{
    private readonly ProtectedSessionStorage _sessionStorage;
    private readonly ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());

    private const string UserSessionKey = "userSession";
    private const string AuthenticationType = "CustomAuth";

    public CustomAuthProvider(ProtectedSessionStorage sessionStorage)
    {
        _sessionStorage = sessionStorage;
    }


    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var userSessionResult = await _sessionStorage.GetAsync<UserSessionVm>(UserSessionKey);
            var userSession = userSessionResult.Success ? userSessionResult.Value : null;

            if (userSession == null)
            {
                return new AuthenticationState(_anonymous);
            }

            if (string.IsNullOrEmpty(userSession.UserName) || string.IsNullOrEmpty(userSession.Role))
            {
                return new AuthenticationState(_anonymous);
            }

            var claimsIdentity = new ClaimsIdentity(new[]
           {
                new Claim(ClaimTypes.Name, userSession.UserName),
                new Claim(ClaimTypes.Role, userSession.Role)
            }, authenticationType: AuthenticationType);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            return new AuthenticationState(claimsPrincipal);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop calls cannot be issued")) { 

            return new AuthenticationState(_anonymous);
        }
        catch (Exception ex)
        {
            return new AuthenticationState(_anonymous);
        }
    }


    public async Task MakeUserAuthenticated(UserSessionVm userSession)
    {
        try
        {
            if (userSession == null || string.IsNullOrEmpty(userSession.UserName) || string.IsNullOrEmpty(userSession.Role))
            {
                return;
            }

            await _sessionStorage.SetAsync(UserSessionKey, userSession);

            var claimsIdentity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, userSession.UserName),
                new Claim(ClaimTypes.Role, userSession.Role)
            }, authenticationType: AuthenticationType);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            var authState = new AuthenticationState(claimsPrincipal);

            NotifyAuthenticationStateChanged(Task.FromResult(authState));
        }
        catch
        {
            throw new Exception("Failed to authenticate user.");
        }
    }


    public async Task MakeUserLogout()
    {
        try
        {
            await _sessionStorage.DeleteAsync(UserSessionKey);
            var authState = new AuthenticationState(_anonymous);
            NotifyAuthenticationStateChanged(Task.FromResult(authState));
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to authenticate user.");
        }
    }
}
