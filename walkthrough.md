# Onion Architecture - Proje Tamamlandı ✅

## Proje Yapısı

```
OnionArchitecture/
├── OnionArchitecture.sln
└── src/
    ├── Core/
    │   ├── OnionArch.Domain/          # Entities, Repositories (interfaces), Exceptions, Enums
    │   └── OnionArch.Application/     # CQRS (MediatR), DTOs, Validators, Mappings, Behaviors
    ├── Infrastructure/
    │   ├── OnionArch.Persistence/     # EF Core DbContext, Repository impl, UnitOfWork, Configs
    │   └── OnionArch.Infrastructure/  # External Services (EmailService)
    └── Presentation/
        └── OnionArch.API/             # Controllers, ExceptionHandlingMiddleware, Program.cs
```

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|-----------|---------------|
| **MediatR** | CQRS pattern (Commands/Queries) |
| **AutoMapper** | Entity ↔ DTO dönüşümleri |
| **FluentValidation** | Command validation (pipeline behavior) |
| **EF Core InMemory** | Veritabanı (geliştirme ortamı) |

## Katmanlar ve İçerikleri

### Domain Layer (Core)
- [BaseEntity](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Domain/Common/BaseEntity.cs#3-9) — Guid Id, CreatedDate, UpdatedDate
- [Product](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Domain/Entities/Product.cs#5-16), [Category](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Domain/Entities/Category.cs#5-13) — Entities with navigation properties
- `IRepository<T>`, [IProductRepository](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Domain/Repositories/IProductRepository.cs#5-9), [ICategoryRepository](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Domain/Repositories/ICategoryRepository.cs#5-8) — Interfaces
- [IUnitOfWork](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Domain/Common/IUnitOfWork.cs#3-7) — Unit of Work interface
- [NotFoundException](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Domain/Exceptions/NotFoundException.cs#5-9), [BadRequestException](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Domain/Exceptions/BadRequestException.cs#3-10) — Domain exceptions

### Application Layer (Core)
- **Products CQRS:** CreateProduct, UpdateProduct, DeleteProduct (Commands) + GetAllProducts, GetProductById (Queries)
- **Categories CQRS:** CreateCategory (Command) + GetAllCategories (Query)
- Her command için FluentValidation Validator
- [ValidationBehavior](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Application/Behaviors/ValidationBehavior.cs#11-15) — MediatR pipeline'ında otomatik validation
- [MappingProfile](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Application/Mappings/MappingProfile.cs#12-27) — AutoMapper profili
- [ServiceRegistration](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Application/ServiceRegistration.cs#9-21) — MediatR, AutoMapper, FluentValidation DI kayıtları

### Persistence Layer (Infrastructure)
- [AppDbContext](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Infrastructure/OnionArch.Persistence/Context/AppDbContext.cs#6-21) — EF Core DbContext (Products, Categories)
- [ProductConfiguration](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Infrastructure/OnionArch.Persistence/Configurations/ProductConfiguration.cs#7-31), [CategoryConfiguration](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Infrastructure/OnionArch.Persistence/Configurations/CategoryConfiguration.cs#7-23) — Fluent API
- `Repository<T>`, [ProductRepository](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Infrastructure/OnionArch.Persistence/Repositories/ProductRepository.cs#10-13), [CategoryRepository](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Infrastructure/OnionArch.Persistence/Repositories/CategoryRepository.cs#7-13) — Concrete implementations
- [UnitOfWork](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Infrastructure/OnionArch.Persistence/UnitOfWork.cs#6-25) — SaveChangesAsync wrapping DbContext
- [ServiceRegistration](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Application/ServiceRegistration.cs#9-21) — InMemoryDatabase + Repository DI kayıtları

### Infrastructure Layer
- [EmailService](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Infrastructure/OnionArch.Infrastructure/Services/EmailService.cs#8-18) — Örnek external service (interface + implementation)
- [ServiceRegistration](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Core/OnionArch.Application/ServiceRegistration.cs#9-21) — DI kayıtları

### API Layer (Presentation)
- [ProductsController](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Presentation/OnionArch.API/Controllers/ProductsController.cs#18-22) — CRUD endpoints (GET, POST, PUT, DELETE)
- [CategoriesController](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Presentation/OnionArch.API/Controllers/CategoriesController.cs#15-19) — GET, POST endpoints  
- [ExceptionHandlingMiddleware](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Presentation/OnionArch.API/Middlewares/ExceptionHandlingMiddleware.cs#8-56) — Global exception handler
- [Program.cs](file:///c:/Users/KARACA/.gemini/antigravity/scratch/OnionArchitecture/src/Presentation/OnionArch.API/Program.cs) — Tüm katman DI registrations

## API Endpoints

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| GET | `/api/products` | Tüm ürünleri listele |
| GET | `/api/products/{id}` | ID ile ürün getir |
| POST | `/api/products` | Yeni ürün oluştur |
| PUT | `/api/products/{id}` | Ürün güncelle |
| DELETE | `/api/products/{id}` | Ürün sil |
| GET | `/api/categories` | Tüm kategorileri listele |
| POST | `/api/categories` | Yeni kategori oluştur |

## Doğrulama Sonuçları

- ✅ `dotnet build` → **0 Hata, 0 Uyarı**
- ✅ `dotnet run` → Uygulama `http://localhost:5211` üzerinde başarıyla çalıştı
- ✅ `POST /api/categories` → **201 Created**
- ✅ `POST /api/products` → **201 Created**  
- ✅ `GET /api/products` → **200 OK** (ürün listesi döndü)
- ✅ `GET /api/categories` → **200 OK** (kategori listesi döndü)
- ✅ Geçersiz veri gönderimi → **400 Bad Request** (FluentValidation hata mesajları Türkçe)
