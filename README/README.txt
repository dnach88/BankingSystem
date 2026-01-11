========================================
             BANKING SYSTEM
========================================


1. DESCRIPTION
----------------------------------------------------
This is a C# console banking application that allows users to create and manage two types of bank accounts:

- Savings Account
- Checking Account

The application provides basic banking operations such as depositing money, withdrawing money, applying interest, and viewing transaction history through a simple menu.


2. FEATURES
----------------------------------------------------
The application allows the user to:

* Create a Savings Account or Checking Account
* Deposit money into an account
* Withdraw money from an account
* Apply interest (Savings Account only)
* View transaction history
* Exit the application


3. ACCOUNT TYPES
----------------------------------------------------
Savings Account:
- Supports deposits and withdrawals
- Earns interest that can be applied using the "Apply Interest" option
- Does not have overdraft limit upon Withdrawal

Checking Account:
- Supports deposits and withdrawals
- Does not earn interest
- Has Overdraft Limit upon Withdrawal


4. HOW TO RUN THE APPLICATION
----------------------------------------------------
1. Open the project in Visual Studio or any C#-compatible IDE.
2. Build the solution to ensure there are no compilation errors.
3. Run the program (Press Ctrl+F5 or click the Run button).
4. Follow the on-screen menu instructions.


5. HOW TO USE
----------------------------------------------------
- When the program starts, the user is prompted to choose an account type.
- After creating an account, a menu will appear with the following options:


1. Deposit - to deposit money to the bank account.
2. Withdraw - to withdraw money from the bank account.
3. Apply Interest - applicable to Savings Accounts only. Applies the interest set during the account creation.
4. Transaction History - displays the list of all transactions made, with their code and type (Deposit or Withdraw)
5. Exit - exits the application


- Enter the number corresponding to the desired action.
- Follow the prompts to enter amounts or confirm actions.


6. ERROR HANDLING
----------------------------------------------------
- Prevents withdrawals that exceed the account balance or overdraft limit, if set.
- Validates user input to ensure correct numerical values are entered.
- Displays appropriate error messages for invalid selections.