using LoiTransfert.AuthState;
using LoiTransfert.Dtos;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;

namespace LoiTransfert.Components.Pages;

public partial class Login
{
    private MudForm _form;
    private bool _isProcessing;
    private LoginModel _loginModel = new();

    [SupplyParameterFromQuery]
    public string? ReturnUrl { get; set; } = string.Empty;

    [CascadingParameter]
    private Task<AuthenticationState> AuthenticationStateTask { get; set; } = default!;

    [Inject]
    private AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

    private InputType passwordInputType = InputType.Password;
    private string passwordIcon = Icons.Material.Filled.VisibilityOff;
    private bool isPasswordVisible = false;
    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthenticationStateTask;
        var user = authState.User;
        if (user.Identity?.IsAuthenticated ?? false)
        {
            _navigationManager.NavigateTo("/");
        }
    }
    private async Task HandleLogin()
    {
        await _form.Validate();

        if (_form.IsValid)
        {
            _isProcessing = true;
            await Task.Delay(1500);
            var customAuthStateProvider = (CustomAuthProvider)AuthStateProvider;
            if (_loginModel.Email.ToLower().Trim() != "admin" || _loginModel.Password.Trim() != "<%0%>")
            {
                Snackbar.Configuration.PositionClass = Defaults.Classes.Position.BottomCenter;
                Snackbar.Add("اسم المستخدم أو كلمة المرور غير صحيحة.", Severity.Error);
                _isProcessing = false;
                return;
            }
            await customAuthStateProvider.MakeUserAuthenticated(new UserSessionVm
            {
                Id = Guid.NewGuid(),
                UserName = "m.elghali",
                Role = "Admin"
            });
            _isProcessing = false;
            _navigationManager.NavigateTo(ReturnUrl ?? "/", forceLoad: false);

        }
    }

    private void TogglePasswordVisibility()
    {
        if (isPasswordVisible)
        {
            isPasswordVisible = false;
            passwordInputType = InputType.Password;
            passwordIcon = Icons.Material.Filled.VisibilityOff;
        }
        else
        {
            isPasswordVisible = true;
            passwordInputType = InputType.Text;
            passwordIcon = Icons.Material.Filled.Visibility;
        }
    }

}
