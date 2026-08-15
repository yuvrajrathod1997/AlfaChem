# Alfa Chem Laboratories – New Website Theme

ASP.NET Core MVC (.NET 8) redesign of https://alfachemlaboratories.com/.
All content (about text, contact details, 88 product categories, AAS Standard Solutions and Biological Stains product tables, certifications, map) is taken from the live site.

## Run
```
dotnet restore
dotnet run
```
Open the URL shown in the terminal (e.g. https://localhost:5001).

## Structure
- `Controllers/HomeController.cs` – Index, About, Products (search + group filter), ProductDetails/{slug}, Contact (POST with validation)
- `Data/SiteData.cs` – all in-memory data (no database)
- `Models/` – ProductCategory, ProductItem, ContactMessage
- `Views/Home/` – Index, About, Products, ProductDetails, Contact, Error
- `Views/Shared/_Layout.cshtml` – navbar, footer, WhatsApp button
- `wwwroot/css/site.css` – theme (Sora / Inter / JetBrains Mono, teal + cyan palette)
- `wwwroot/js/site.js` – table live filter, scroll effects

## New in this theme
- Reagent-label style hero card, product families, quality strip, certifications, CTA band
- Products page: search box, group filter chips, A–Z index, sticky letters
- Product detail: sticky header table, live filter, MSDS/COA request links, prev/next category
- Contact form with server + client-side validation
- Fully responsive, reduced-motion friendly

## Notes
- Images/logo are loaded from the live site URLs (`https://alfachemlaboratories.com/Images/...`). Copy them into `wwwroot/img/` before final deployment.
- Only two categories have product rows filled (AAS Standard Solutions, Biological Stains and Dyes). Other categories show a "request the catalogue" panel – add rows in `SiteData.cs` the same way.
