# Testone — Whey Protein Store

A starter full-stack e-commerce solution:
- Angular standalone frontend
- ASP.NET Core 8 Web API
- SQL Server schema
- Product catalogue, cart, registration/login, order creation
- Razorpay integration preparation (live payments remain disabled until server-side order creation, signature verification, and webhooks are configured)
- WhatsApp contact link

## Prerequisites
- .NET 8 SDK
- Node.js 20+ and Angular CLI
- SQL Server (LocalDB, Express, or hosted SQL Server)

## 1. Database
Run `database/schema.sql` against a new SQL Server database named `TestoneDb`.
Update the connection string in `backend/Testone.Api/appsettings.json`.

## 2. Backend
```bash
cd backend/Testone.Api
dotnet restore
dotnet run
```
API runs at `http://localhost:5080`; Swagger is at `/swagger` in Development.

Set a strong JWT signing key using environment variable `Jwt__Key` (at least 32 characters).
Set `ConnectionStrings__Default` for your SQL Server connection.

## 3. Frontend
```bash
cd frontend
npm install
npm start
```
Open `http://localhost:4200`.

## 4. Configure before production
- Set a real SQL Server connection string and a strong JWT key via environment variables/secrets.
- Configure Razorpay key ID/secret on the server and implement webhook signature verification. Do not put the secret in Angular.
- Replace the WhatsApp placeholder number in `src/app/app.component.ts`.
- Add HTTPS, email verification, password reset, rate limiting, logging, backups, privacy/terms/returns pages, and payment/order reconciliation.
- Seed real product information, prices, stock, nutrition facts, allergen warnings, batch/expiry data, and supplier/brand authorization.
- Review applicable Indian GST, consumer protection, food/supplement labelling and payment requirements before launch.

This is a runnable starter, not a production-certified store. Live payment capture is deliberately not enabled until Razorpay credentials and webhook verification are configured.


## Your requested settings
- WhatsApp contact is configured as `+91 97421 77177` in `frontend/src/app/app.component.ts`.
- Payment provider selected: Razorpay.
- Hosting preference: free tier initially.

## Razorpay setup checklist
1. Create/sign in to your Razorpay account and complete the required business/KYC onboarding.
2. In Razorpay Dashboard, create API keys for Test Mode first.
3. Keep the Key Secret private. Do not put it in Angular, source control, chat, or a public environment variable.
4. The current starter does not yet create Razorpay Orders or verify payment signatures/webhooks. Do not accept live payments until those server-side steps are implemented and tested.
5. Use test credentials only during integration; switch to live credentials only after successful testing and account approval.
