# Practical 7 – Course Feedback (ASP.NET Core MVC)

Demonstrates Layout, Partial View, HTML/Tag Helpers and validation.

## Setup
```bash
dotnet new mvc -n Practical7_CourseFeedback
cd Practical7_CourseFeedback
```
Then copy `Models/`, `Controllers/`, `Views/` and `Program.cs` from this folder over the generated ones
(the template already includes `Views/Shared/_ValidationScriptsPartial.cshtml`).

```bash
dotnet run
```

## Concepts
- **Layout** – `_Layout.cshtml` wraps every page (`RenderBody`).
- **Partial view** – `_FeedbackForm.cshtml` is reused via `<partial name="_FeedbackForm" />`.
- **Validation** – Data annotations on the model + `ModelState.IsValid` on the server + client-side jQuery validation.
- **Anti-forgery** – `[ValidateAntiForgeryToken]` (the form tag helper adds the token automatically).
- **Post/Redirect/Get** – valid submit redirects to avoid duplicate posts on refresh.
