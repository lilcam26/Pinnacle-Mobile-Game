using UnityEngine;
using UnityEngine.UI;
using Firebase;
using Firebase.Auth;
using System.Threading.Tasks;
using TMPro;

[DisallowMultipleComponent]
public class FirebaseAuthManager : MonoBehaviour
{
    [Header("Input Fields")]
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Button loginButton; 

    private FirebaseAuth auth;

    void Awake()
    {
        auth = FirebaseAuth.DefaultInstance;
    }

    public async void OnLoginButtonPressed()
    {
        string email = emailInput ? emailInput.text.Trim() : string.Empty;
        string password = passwordInput ? passwordInput.text : string.Empty;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            SetStatus("Please fill in both fields.");
            return;
        }

        SetInteractable(false);
        SetStatus("Logging in...");

        try
        {
            await TrySignInOrCreateAsync(email, password);
        }
        finally
        {
            SetInteractable(true);
        }
    }

    private async Task TrySignInOrCreateAsync(string email, string password)
    {
        try
        {
            var signInResult = await auth.SignInWithEmailAndPasswordAsync(email, password);
            var user = signInResult.User;

            Debug.Log("Signed in successfully.");
            SetStatus("Login successful!");
            UserData.Initialize(email, user.UserId, false);
            return;
        }
        catch (FirebaseException fae)
        {
            AuthError errorCode = (AuthError)fae.ErrorCode;
            Debug.Log($"Sign-in failed: {errorCode} - {fae.Message}");
        }
        catch (System.Exception ex)
        {
            Debug.Log($"Sign-in failed: {ex.Message}");
        }

        try
        {
            var createResult = await auth.CreateUserWithEmailAndPasswordAsync(email, password);
            var user = createResult.User;

            Debug.Log("Account created.");
            SetStatus("Account created!");
            UserData.Initialize(email, user.UserId, true);
        }
        catch (FirebaseException fae)
        {
            AuthError errorCode = (AuthError)fae.ErrorCode;
            Debug.LogWarning($"CreateUser failed: {errorCode} - {fae.Message}");
            SetStatus(MapFirebaseAuthError(errorCode));
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"CreateUser failed: {ex.Message}");
            SetStatus("Authentication error. Please try again.");
        }
    }

    private void SetInteractable(bool value)
    {
        if (loginButton) loginButton.interactable = value;
        if (emailInput) emailInput.interactable = value;
        if (passwordInput) passwordInput.interactable = value;
    }

    private void SetStatus(string msg)
    {
        if (statusText) statusText.text = msg;
    }

    private static string MapFirebaseAuthError(AuthError errorCode)
    {
        switch (errorCode)
        {
            case AuthError.InvalidEmail:        return "Invalid email format.";
            case AuthError.WrongPassword:       return "Incorrect password.";
            case AuthError.UserNotFound:        return "No account found. Check your email or create one.";
            case AuthError.EmailAlreadyInUse:   return "Email already in use. Try logging in.";
            case AuthError.WeakPassword:        return "Password is too weak.";
            case AuthError.MissingEmail:        return "Please enter an email.";
            case AuthError.MissingPassword:     return "Please enter a password.";
            case AuthError.NetworkRequestFailed:return "Network error. Check your connection.";
            case AuthError.TooManyRequests:     return "Too many attempts. Please wait a moment.";
            default:                             return "Authentication error. Please try again.";
        }
    }
}