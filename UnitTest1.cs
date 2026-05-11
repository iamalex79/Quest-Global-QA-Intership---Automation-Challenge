using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace AutomationExerciseTests;

[TestFixture]
public class AutomationTests : PageTest
{
    private readonly string baseUrl = "https://automationexercise.com/";
    private readonly string myEmail = "draghicialex989@gmail.com";
    private readonly string myPassword = "Alex123!";

    [SetUp]
    public async Task Setup()
    {
        await Page.GotoAsync(baseUrl);

        // Acceptăm Cookies/Consent dacă apare
        try 
        {
            var consentButton = Page.Locator("button:has-text('Consent'), button:has-text('AGREE')");
            if (await consentButton.CountAsync() > 0) 
            {
                await consentButton.ClickAsync();
            }
        }
        catch { /* Ignorăm dacă nu apare popup-ul */ }
    }

    // Funcție pentru a evita blocajele de reclame Google
    private async Task HandleAds()
    {
        if (Page.Url.Contains("#google_vignette"))
        {
            await Page.GotoAsync(baseUrl);
        }
    }

    [Test]
    public async Task Test01_RegisterUser()
    {
        string dynamicEmail = "alex_test_" + DateTime.Now.Ticks + "@gmail.com";
        await Page.ClickAsync("a[href='/login']");
        await Page.FillAsync("[data-qa='signup-name']", "Alex");
        await Page.FillAsync("[data-qa='signup-email']", dynamicEmail);
        await Page.ClickAsync("[data-qa='signup-button']");

        await Expect(Page.Locator("text=Enter Account Information")).ToBeVisibleAsync();
        await Page.CheckAsync("#id_gender1");
        await Page.FillAsync("[data-qa='password']", myPassword);
        await Page.FillAsync("[data-qa='first_name']", "Alex");
        await Page.FillAsync("[data-qa='last_name']", "Draghici");
        await Page.FillAsync("[data-qa='address']", "Craiova, Romania");
        await Page.SelectOptionAsync("[data-qa='country']", "Canada");
        await Page.FillAsync("[data-qa='state']", "Ontario");
        await Page.FillAsync("[data-qa='city']", "Toronto");
        await Page.FillAsync("[data-qa='zipcode']", "200100");
        await Page.FillAsync("[data-qa='mobile_number']", "0722000111");
        await Page.ClickAsync("[data-qa='create-account']");
        
        await HandleAds();
        await Expect(Page.Locator("[data-qa='account-created']")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test02_LoginCorrect()
    {
        await Page.ClickAsync("a[href='/login']");
        await Page.FillAsync("[data-qa='login-email']", myEmail);
        await Page.FillAsync("[data-qa='login-password']", myPassword);
        await Page.ClickAsync("[data-qa='login-button']");
        
        await HandleAds();
        await Expect(Page.Locator("text=Logged in as Alex")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test03_LoginIncorrect()
    {
        await Page.ClickAsync("a[href='/login']");
        await Page.FillAsync("[data-qa='login-email']", myEmail);
        await Page.FillAsync("[data-qa='login-password']", "ParolaGresita999");
        await Page.ClickAsync("[data-qa='login-button']");
        
        await Expect(Page.Locator("text=your email or password is incorrect!")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test04_Logout()
    {
        // Ne asigurăm că suntem logați înainte de logout
        await Page.ClickAsync("a[href='/login']");
        await Page.FillAsync("[data-qa='login-email']", myEmail);
        await Page.FillAsync("[data-qa='login-password']", myPassword);
        await Page.ClickAsync("[data-qa='login-button']");
        await HandleAds();

        await Page.ClickAsync("a[href='/logout']");
        await Expect(Page).ToHaveURLAsync(new Regex(".*login"));
    }

    [Test]
    public async Task Test05_RegisterExistingEmail()
    {
        await Page.ClickAsync("a[href='/login']");
        await Page.FillAsync("[data-qa='signup-name']", "Alex");
        await Page.FillAsync("[data-qa='signup-email']", myEmail);
        await Page.ClickAsync("[data-qa='signup-button']");
        
        await Expect(Page.Locator("text=Email Address already exist!")).ToBeVisibleAsync();
    }

[Test]
    public async Task Test06_ContactUsForm()
    {
        // Navigăm direct la pagina de contact
        await Page.GotoAsync(baseUrl + "contact_us");
        
        await Page.FillAsync("[data-qa='name']", "Alex");
        await Page.FillAsync("[data-qa='email']", myEmail);
        await Page.FillAsync("[data-qa='subject']", "Internship Question");
        await Page.FillAsync("[data-qa='message']", "Test automated message for Quest.");

        async void HandleDialog(object sender, IDialog dialog) => await dialog.AcceptAsync();
        
        Page.Dialog += HandleDialog;

        await Page.ClickAsync("[data-qa='submit-button']");

        var successMessage = Page.Locator("div.status.alert.alert-success");
        await successMessage.WaitForAsync(new() { State = WaitForSelectorState.Visible });

        await Expect(successMessage).ToContainTextAsync("Success", new() { Timeout = 10000 });

        Page.Dialog -= HandleDialog;

        await Page.ClickAsync("a.btn.btn-success:has-text(' Home')");
        await HandleAds();
    }

    [Test]
    public async Task Test07_VerifyProducts()
    {
        await Page.ClickAsync("a[href='/products']");
        await HandleAds();
        await Expect(Page.Locator("text=All Products")).ToBeVisibleAsync();
        await Page.ClickAsync("(//a[text()='View Product'])[1]");
        await Expect(Page.Locator(".product-information")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test08_SearchProduct()
    {
        await Page.ClickAsync("a[href='/products']");
        await HandleAds();
        await Page.FillAsync("#search_product", "Blue Top");
        await Page.ClickAsync("#submit_search");
        await Expect(Page.Locator("text=Searched Products")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test09_VerifySubscription()
    {
        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        await Page.FillAsync("#susbscribe_email", myEmail);
        await Page.ClickAsync("#subscribe");
        await Expect(Page.Locator("#success-subscribe")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test10_AddToCart()
    {
        await Page.ClickAsync("a[href='/products']");
        await HandleAds();
        await Page.Locator(".add-to-cart").First.ClickAsync();
        await Page.ClickAsync("u:has-text('View Cart')");
        await Expect(Page.Locator("#cart_info")).ToBeVisibleAsync();
    }
}