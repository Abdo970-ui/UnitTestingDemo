using MyApp;
using Reqnroll;

namespace MyApp.BddTests;

[Binding]
public class BankAccountSteps
{
    private BankAccount _account = new();
    private Exception? _error;

    [Given("a new bank account")]
    public void GivenANewBankAccount()
    {
        _account = new BankAccount();
    }

    [Given("an account with a balance of {int}")]
    public void GivenAnAccountWithABalanceOf(int balance)
    {
        _account = new BankAccount();
        _account.Deposit(balance);
    }

    [When("I deposit {int}")]
    public void WhenIDeposit(int amount)
    {
        _account.Deposit(amount);
    }

    [When("I withdraw {int}")]
    public void WhenIWithdraw(int amount)
    {
        _account.Withdraw(amount);
    }

    [When("I try to deposit {int}")]
    public void WhenITryToDeposit(int amount)
    {
        Try(() => _account.Deposit(amount));
    }

    [When("I try to withdraw {int}")]
    public void WhenITryToWithdraw(int amount)
    {
        Try(() => _account.Withdraw(amount));
    }

    [Then("the balance should be {int}")]
    public void ThenTheBalanceShouldBe(int expected)
    {
        Assert.Equal(expected, _account.Balance);
    }

    [Then("the operation should fail with {string}")]
    public void ThenTheOperationShouldFailWith(string message)
    {
        Assert.NotNull(_error);
        Assert.Equal(message, _error.Message);
    }

    private void Try(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            _error = ex;
        }
    }
}
