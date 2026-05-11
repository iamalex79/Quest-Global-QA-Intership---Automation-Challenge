# Quest Global QA Internship - Automation Challenge

This repository contains the technical assessment for the **QA Manual and Automation Internship** at Quest Global. The project focuses on testing the [Automation Exercise](https://automationexercise.com/) web application using modern automation tools and a structured testing strategy.

## 🚀 Project Overview

The assessment is divided into two main parts:
1. **Manual Test Plan:** A comprehensive document outlining testing strategies, critical scenarios, and proposed application improvements.
2. **Automated Testing:** A suite of 10 core end-to-end (E2E) test cases implemented with **Playwright** and **C#**.

## 🛠️ Tech Stack

* **Language:** C# (.NET 8.0)
* **Testing Framework:** NUnit
* **Automation Tool:** Microsoft Playwright
* **IDE:** Visual Studio Code / Visual Studio 2022

## 📋 Automated Test Cases

The following 10 scenarios from the official "Test Cases" section of the website were automated:

1. **User Registration:** Dynamic email generation to ensure repeatability.
2. **Login (Correct Credentials):** Verification of successful authentication.
3. **Login (Incorrect Credentials):** Validation of error messaging.
4. **Logout:** Ensuring session termination.
5. **Existing Email Registration:** Verifying duplicate account prevention.
6. **Contact Us Form:** Handling browser dialogs and form submission.
7. **Product Navigation:** Verifying visibility of "All Products" and details.
8. **Product Search:** Testing search functionality with specific keywords.
9. **Footer Subscription:** Verifying the newsletter subscription flow.
10. **Cart Management:** Adding products to the cart and verifying visibility.

## 🔧 Setup & Installation

To run this project locally, follow these steps:

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/iamalex79/Quest-Global-QA-Intership---Automation-Challenge]https://github.com/iamalex79/Quest-Global-QA-Intership---Automation-Challenge)
   cd AutomationExerciseTests
