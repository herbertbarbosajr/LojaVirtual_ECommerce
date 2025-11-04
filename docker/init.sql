-- Criação das tabelas para PostgreSQL

-- Tabela Users
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" varchar(255) NOT NULL,
    "Email" varchar(255) UNIQUE NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now()
);

-- Tabela Categories
CREATE TABLE IF NOT EXISTS "Categories" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" varchar(255) NOT NULL,
    "Description" text,
    "CreatedAt" timestamp with time zone DEFAULT now()
);

-- Tabela Products
CREATE TABLE IF NOT EXISTS "Products" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" varchar(255) NOT NULL,
    "Description" text,
    "Price" decimal(18,2) NOT NULL,
    "StockQuantity" int NOT NULL DEFAULT 0,
    "CategoryId" uuid,
    "CreatedAt" timestamp with time zone DEFAULT now(),
    CONSTRAINT "FK_Products_Categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "Categories"("Id") ON DELETE SET NULL
);

-- Tabela ShoppingCarts
CREATE TABLE IF NOT EXISTS "ShoppingCarts" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "UserId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now(),
    CONSTRAINT "FK_ShoppingCarts_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE CASCADE
);

-- Tabela CartItems
CREATE TABLE IF NOT EXISTS "CartItems" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "ShoppingCartId" uuid NOT NULL,
    "ProductId" uuid NOT NULL,
    "Quantity" int NOT NULL,
    "UnitPrice" decimal(18,2) NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now(),
    CONSTRAINT "FK_CartItems_ShoppingCarts_ShoppingCartId" FOREIGN KEY ("ShoppingCartId") REFERENCES "ShoppingCarts"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_CartItems_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products"("Id") ON DELETE CASCADE
);

-- Tabela Orders
CREATE TABLE IF NOT EXISTS "Orders" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "UserId" uuid NOT NULL,
    "OrderDate" timestamp with time zone DEFAULT now(),
    "TotalAmount" decimal(18,2) NOT NULL,
    "Status" varchar(50) NOT NULL DEFAULT 'Pending',
    "CreatedAt" timestamp with time zone DEFAULT now(),
    CONSTRAINT "FK_Orders_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE CASCADE
);

-- Tabela OrderItems
CREATE TABLE IF NOT EXISTS "OrderItems" (
    "Id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "OrderId" uuid NOT NULL,
    "ProductId" uuid NOT NULL,
    "Quantity" int NOT NULL,
    "UnitPrice" decimal(18,2) NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now(),
    CONSTRAINT "FK_OrderItems_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_OrderItems_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products"("Id") ON DELETE CASCADE
);

-- Índices para melhor performance
CREATE INDEX IF NOT EXISTS "IX_ShoppingCarts_UserId" ON "ShoppingCarts"("UserId");
CREATE INDEX IF NOT EXISTS "IX_CartItems_ShoppingCartId" ON "CartItems"("ShoppingCartId");
CREATE INDEX IF NOT EXISTS "IX_CartItems_ProductId" ON "CartItems"("ProductId");
CREATE INDEX IF NOT EXISTS "IX_Orders_UserId" ON "Orders"("UserId");
CREATE INDEX IF NOT EXISTS "IX_OrderItems_OrderId" ON "OrderItems"("OrderId");
CREATE INDEX IF NOT EXISTS "IX_OrderItems_ProductId" ON "OrderItems"("ProductId");
CREATE INDEX IF NOT EXISTS "IX_Products_CategoryId" ON "Products"("CategoryId");
