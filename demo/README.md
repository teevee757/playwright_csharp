# Demo E-Commerce Application

This is a comprehensive demo application for testing the Playwright Test Framework. It includes a wide variety of UI elements and interactions to enable thorough testing.

## Architecture

- **DemoApp.Web** (Port 5001): ASP.NET Core web application serving static HTML/CSS/JS
- **DemoApp.Api** (Port 5000): ASP.NET Core REST API with in-memory data storage

## Features

### Pages

1. **Home Page** (`/`)
   - Welcome page with navigation
   - Hero section with call-to-action

2. **Login/Register** (`/login`)
   - Tab-based interface
   - Form validation
   - Authentication flow

3. **Products** (`/products`)
   - Product catalog with 12 sample products
   - Search functionality
   - Category filter (laptops, phones, tablets, accessories)
   - Brand filter (Apple, Samsung, Dell, HP)
   - Price range filter
   - Sort options (featured, price low-high, price high-low, name)
   - In-stock filter
   - Add to cart functionality

4. **Shopping Cart** (`/cart`)
   - View cart items
   - Update quantities
   - Remove items
   - Promo code support (SAVE10, FREESHIP)
   - Order summary with tax and shipping

5. **Checkout** (`/checkout`)
   - Multi-section form (customer info, shipping, payment)
   - Shipping method selection (standard, express, overnight)
   - Form validation and formatting
   - Order placement

6. **Advanced Elements** (`/advanced`)
   - Shadow DOM
   - Dynamic content loading
   - Drag and drop
   - File upload
   - Date picker
   - Range slider
   - Color picker
   - Modal dialog
   - Alert/Confirm/Prompt dialogs
   - Context menu
   - Nested elements
   - IFrame

### API Endpoints

#### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

#### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user

#### Orders
- `POST /api/orders` - Create order
- `GET /api/orders/{id}` - Get order by ID

#### Health
- `GET /health` - Health check

## Running the Demo

### Using Docker Compose (Recommended)

```bash
# Start both applications
docker compose up -d

# Stop applications
docker compose down

# View logs
docker compose logs -f
```

### Using Helper Scripts

```bash
# macOS/Linux
./scripts/start-demo-apps.sh
./scripts/stop-demo-apps.sh

# Windows
.\scripts\start-demo-apps.ps1
.\scripts\stop-demo-apps.ps1
```

### Using Kiro Skill

```
start demo
stop demo
restart demo
demo status
demo logs
rebuild demo
```

### Manual (Development)

```bash
# Terminal 1 - API
cd demo/DemoApp.Api
dotnet run

# Terminal 2 - Web
cd demo/DemoApp.Web
dotnet run
```

## URLs

- Web Application: http://localhost:5001
- API: http://localhost:5000
- API Health: http://localhost:5000/health

## Testing Scenarios

This demo application supports testing for:

- Form interactions and validation
- Navigation and routing
- Search and filtering
- Shopping cart state management
- Multi-step workflows (checkout)
- Dynamic content loading
- Shadow DOM interactions
- Drag and drop
- File uploads
- Modal dialogs
- Context menus
- IFrames
- API integration
- Responsive design
- Accessibility features

## Data

All data is stored in-memory and resets when containers restart. This ensures a clean state for each test run.

### Sample Promo Codes
- `SAVE10` - 10% discount
- `FREESHIP` - Free shipping

### Sample Products
- 12 products across 4 categories
- Mix of in-stock and out-of-stock items
- Price range: $59 - $2,499

## Development Notes

- StyleCop is disabled for demo projects to allow flexible code organization
- CORS is enabled on the API to allow cross-origin requests from the web app
- The web app uses localStorage for cart and user session management
- The API uses in-memory collections for data storage
- Both applications are configured for development mode with detailed error pages
