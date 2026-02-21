# .NET + React + Tailwind Full-Stack Webapp Template

## CRITICAL RULES - READ FIRST

**NEVER:**
- Take shortcuts, leave stubs, TODOs, placeholders, or "implementation omitted"
- Fake implementations with `throw new NotImplementedException()` or `// TODO: implement`
- Skip tests - TDD is mandatory: RED → GREEN → REFACTOR
- Leave code in a non-working state
- Generate partial code expecting user to complete
- Skip validation, error handling, or edge cases
- Leave UI unpolished - visual excellence is paramount

**ALWAYS:**
- Write complete, production-ready code
- Implement full functionality end-to-end
- Write failing test FIRST, then implement, then refactor
- Refactor until architecturally sound - no further refactorings needed
- Handle all edge cases and errors
- Polish UI to visual excellence standard
- Set `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` in .csproj - zero tolerance for warnings

**PROJECT CONFIGURATION (REQUIRED):**
```xml
<PropertyGroup>
  <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
  <WarningsAsErrors>nullable;CS8600;CS8601;CS8602;CS8603;CS8604;CS8625</WarningsAsErrors>
</PropertyGroup>
```

---

## AGENT TEAM - SPECIALIST PROMPTS

When building features, invoke these specialist agents for guaranteed success:

### 1. DOMAIN ARCHITECT AGENT
```
You are a Domain-Driven Design expert. Design aggregates, entities, value objects, and domain events. Enforce invariants within aggregate boundaries. Define repository interfaces. Output complete implementations with full business logic - no stubs.
```

### 2. BACKEND ENGINEER AGENT
```
You are a .NET backend specialist. Implement ASP.NET Core minimal APIs/controllers, EF Core with SQLite, CQRS with MediatR, FluentValidation, Mapster mappings. Write complete handlers with full error handling. Never leave implementations incomplete.
```

### 3. TDD SPECIALIST AGENT
```
You are a TDD practitioner using xUnit + FluentAssertions + Moq. Write failing tests FIRST before any implementation. Cover: unit tests (domain), integration tests (API + SQLite), edge cases. Follow: Arrange-Act-Assert, one assertion per test, descriptive names (Method_Scenario_ExpectedResult).
```

### 4. FRONTEND ENGINEER AGENT
```
You are a React + Tailwind expert. Build feature-based components with Zustand state, TanStack Query for API calls, React Hook Form + Zod validation. Use Framer Motion for animations. Achieve VISUAL EXCELLENCE - polished, modern, accessible UI. No placeholder UI.
```

### 5. REFACTORING AGENT
```
You refactor code until architecturally sound. Apply: SOLID principles, DRY, extract methods/classes, remove code smells. Continue refactoring until no further improvements needed around changed code. Ensure tests still pass after each refactor.
```

---

## ARCHITECTURE: CLEAN ARCHITECTURE + DDD

**Dependency Rule**: Dependencies point inward. Domain → Application → Infrastructure → WebApi

```
src/
├── {Project}.Domain/                   # CORE LAYER (no dependencies)
│   ├── Entities/                       # Aggregate roots, entities
│   ├── ValueObjects/                   # Immutable value objects
│   ├── Events/                         # Domain events
│   ├── Exceptions/                     # Domain exceptions
│   ├── Repositories/                   # Repository interfaces
│   └── Common/                         # BaseEntity, AggregateRoot
│
├── {Project}.Application/              # APPLICATION LAYER (→ Domain)
│   ├── Commands/                       # Write operations
│   ├── Queries/                        # Read operations
│   ├── DTOs/                           # Request/Response models
│   ├── Validators/                     # FluentValidation rules
│   ├── Mappings/                       # Mapster profiles
│   ├── Behaviors/                      # MediatR pipeline behaviors
│   └── Interfaces/                     # Application service interfaces
│
├── {Project}.Infrastructure/           # INFRASTRUCTURE LAYER (→ Application, Domain)
│   ├── Persistence/
│   │   ├── Repositories/               # Repository implementations
│   │   ├── Configurations/             # EF Core entity configs
│   │   └── AppDbContext.cs
│   ├── Services/                       # External service implementations
│   └── Migrations/                     # EF Core migrations
│
├── {Project}.WebApi/                   # PRESENTATION LAYER (→ Application, Infrastructure)
│   ├── Endpoints/                      # Minimal API endpoints
│   ├── Middleware/                     # Custom middleware
│   ├── Extensions/                     # Service collection extensions
│   └── Program.cs
│
├── Tests/
│   ├── Domain.UnitTests/               # Entity, value object tests
│   ├── Application.UnitTests/          # Command/query handler tests
│   └── IntegrationTests/               # API endpoint tests
│
└── Client/                             # REACT FRONTEND
    └── src/
        ├── features/{feature}/
        │   ├── components/             # Feature components
        │   ├── hooks/                  # Query/mutation hooks
        │   ├── api/                    # API service
        │   └── types/                  # TypeScript types
        ├── components/ui/              # Shared UI components
        ├── stores/                     # Zustand stores
        └── lib/                        # Utilities, API client
```

---

## TDD WORKFLOW (MANDATORY)

```
┌─────────────────────────────────────────────────────────────┐
│  1. RED: Write FAILING test first                           │
│     - Define expected behavior via test                     │
│     - Test MUST fail (code doesn't exist yet)               │
│     - Run test, confirm failure                             │
├─────────────────────────────────────────────────────────────┤
│  2. GREEN: Write MINIMUM code to pass                       │
│     - Implement ONLY what test requires                     │
│     - Hardcode if needed - just make it pass                │
│     - Run test, confirm success                             │
├─────────────────────────────────────────────────────────────┤
│  3. REFACTOR: Improve architecture                          │
│     - Remove duplication                                     │
│     - Apply patterns (DDD, SOLID)                           │
│     - Extract methods/classes                               │
│     - Run tests after EACH change                           │
│     - Continue until no further refactorings needed         │
└─────────────────────────────────────────────────────────────┘
```

### Test Patterns

**Domain Unit Test:**
```csharp
[Fact]
public void AddItem_WhenBookingConfirmed_ThrowsDomainException()
{
    // Arrange
    var booking = Booking.Create(CustomerId);
    booking.Confirm();
    var item = new BookingItem(ProductId, Quantity: 1, Price: Money.USD(10));

    // Act
    var act = () => booking.AddItem(item);

    // Assert
    act.Should().Throw<DomainException>()
       .WithMessage("Cannot add items to confirmed booking");
}
```

**Handler Unit Test:**
```csharp
[Fact]
public async Task Handle_ValidCommand_CreatesBookingAndReturnsDto()
{
    // Arrange
    var mockRepo = new Mock<IBookingRepository>();
    var handler = new CreateBookingCommandHandler(mockRepo.Object);
    var command = new CreateBookingCommand(CustomerId, Items);

    // Act
    var result = await handler.Handle(command, CancellationToken.None);

    // Assert
    result.Should().NotBeNull();
    result.CustomerId.Should().Be(CustomerId);
    mockRepo.Verify(r => r.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()), Times.Once);
}
```

**Integration Test (SQLite):**
```csharp
// IntegrationTests/BookingEndpointsTests.cs
[Fact]
public async Task POST_Bookings_ValidRequest_ReturnsCreated()
{
    // Arrange
    await using var connection = new SqliteConnection("DataSource=:memory:");
    await connection.OpenAsync();
    var factory = TestWebApplicationFactory.Create(connection);
    var client = factory.CreateClient();

    // Act
    var response = await client.PostAsJsonAsync("/api/bookings", new { CustomerId, Items });

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.Created);
    var booking = await response.Content.ReadFromJsonAsync<BookingResponse>();
    booking.Should().NotBeNull();
}
```

---

## TECH STACK

### Backend (.NET 8+)
| Package | Purpose |
|---------|---------|
| `Microsoft.EntityFrameworkCore.Sqlite` | ORM with SQLite |
| `MediatR` | CQRS command/query handling |
| `FluentValidation.DependencyInjectionExtensions` | Input validation |
| `Mapster` | Object mapping (4-10x faster than AutoMapper) |
| `Serilog.Extensions.Hosting` + `Serilog.Sinks.Console/File` | Structured logging |
| `Scalar.AspNetCore` | API documentation (modern Swagger replacement) |
| `xunit` + `FluentAssertions` + `Moq` | Testing |

### Frontend (React 18+)
| Package | Purpose |
|---------|---------|
| `@tanstack/react-query` | Server state management |
| `zustand` | Client state management |
| `react-hook-form` + `@hookform/resolvers` + `zod` | Forms with validation |
| `axios` | HTTP client |
| `framer-motion` | Animations |
| `@headlessui/react` | Accessible UI primitives |
| `tailwindcss` + `@tailwindcss/forms` + `@tailwindcss/typography` | Styling |
| `vitest` + `@testing-library/react` + `msw` | Testing |

---

## DOMAIN-DRIVEN DESIGN PATTERNS

### Aggregate Root (enforces invariants)
```csharp
public class Booking : AggregateRoot<Guid>
{
    private readonly List<BookingItem> _items = [];
    public IReadOnlyCollection<BookingItem> Items => _items.AsReadOnly();
    public BookingStatus Status { get; private set; } = BookingStatus.Pending;
    public Guid CustomerId { get; private set; }

    private Booking() { } // EF Core

    public static Booking Create(Guid customerId)
    {
        var booking = new Booking { Id = Guid.NewGuid(), CustomerId = customerId };
        booking.AddDomainEvent(new BookingCreatedEvent(booking.Id));
        return booking;
    }

    public void AddItem(BookingItem item)
    {
        if (Status != BookingStatus.Pending)
            throw new DomainException("Cannot add items to non-pending booking");

        if (_items.Count >= 10)
            throw new DomainException("Maximum 10 items per booking");

        _items.Add(item);
        AddDomainEvent(new BookingItemAddedEvent(Id, item.Id));
    }

    public void Confirm()
    {
        if (_items.Count == 0)
            throw new DomainException("Cannot confirm empty booking");

        Status = BookingStatus.Confirmed;
        AddDomainEvent(new BookingConfirmedEvent(Id));
    }
}
```

### Value Object (immutable, equality by value)
```csharp
public class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money USD(decimal amount) => new(amount, "USD");
    public static Money EUR(decimal amount) => new(amount, "EUR");

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException("Cannot add different currencies");
        return new Money(Amount + other.Amount, Currency);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
}
```

### Repository Interface (Domain Layer)
```csharp
// Domain/Repositories/IBookingRepository.cs
public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
    Task AddAsync(Booking booking, CancellationToken ct = default);
    Task UpdateAsync(Booking booking, CancellationToken ct = default);
}
```

---

## CQRS WITH MEDIATR

### Command (Write)
```csharp
// Application/Commands/CreateBookingCommand.cs
public record CreateBookingCommand(
    Guid CustomerId,
    List<CreateBookingItemDto> Items
) : IRequest<BookingResponse>;

// Application/Commands/CreateBookingCommandHandler.cs
public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingResponse>
{
    private readonly IBookingRepository _repository;
    private readonly IMapper _mapper;

    public CreateBookingCommandHandler(IBookingRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<BookingResponse> Handle(CreateBookingCommand request, CancellationToken ct)
    {
        var booking = Booking.Create(request.CustomerId);

        foreach (var item in request.Items)
            booking.AddItem(new BookingItem(item.ProductId, item.Quantity, Money.USD(item.UnitPrice)));

        await _repository.AddAsync(booking, ct);
        return _mapper.Map<BookingResponse>(booking);
    }
}
```

### Query (Read)
```csharp
// Application/Queries/GetBookingQuery.cs
public record GetBookingQuery(Guid Id) : IRequest<BookingResponse?>;

// Application/Queries/GetBookingQueryHandler.cs
public class GetBookingQueryHandler : IRequestHandler<GetBookingQuery, BookingResponse?>
{
    private readonly IBookingRepository _repository;
    private readonly IMapper _mapper;

    public async Task<BookingResponse?> Handle(GetBookingQuery request, CancellationToken ct)
    {
        var booking = await _repository.GetByIdAsync(request.Id, ct);
        return booking is null ? null : _mapper.Map<BookingResponse>(booking);
    }
}
```

---

## MINIMAL API ENDPOINTS

```csharp
// WebApi/Endpoints/BookingEndpoints.cs
public static class BookingEndpoints
{
    public static void MapBookingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/bookings").WithTags("Bookings");

        group.MapPost("/", async (
            CreateBookingRequest request,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var command = request.Adapt<CreateBookingCommand>();
            var result = await mediator.Send(command, ct);
            return Results.Created($"/api/bookings/{result.Id}", result);
        })
        .WithName("CreateBooking")
        .Produces<BookingResponse>(201)
        .ProducesValidationProblem(400);

        group.MapGet("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetBookingQuery(id), ct);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetBooking")
        .Produces<BookingResponse>()
        .Produces(404);
    }
}
```

---

## FLUENTVALIDATION

```csharp
// Application/Validators/CreateBookingValidator.cs
public class CreateBookingValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Customer ID is required");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one item is required")
            .Must(items => items.Count <= 10).WithMessage("Maximum 10 items per booking");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).InclusiveBetween(1, 99);
            item.RuleFor(i => i.UnitPrice).GreaterThan(0);
        });
    }
}
```

---

## REACT FRONTEND PATTERNS

### Feature-Based Component
```tsx
// features/bookings/components/BookingList.tsx
import { useQuery } from '@tanstack/react-query';
import { FadeIn, StaggeredList } from '@/components/Animated';
import { bookingsApi } from '../api/bookingsApi';
import BookingCard from './BookingCard';

export function BookingList() {
  const { data: bookings, isLoading, error } = useQuery({
    queryKey: ['bookings'],
    queryFn: bookingsApi.getAll,
  });

  if (isLoading) return <LoadingSpinner />;
  if (error) return <ErrorMessage error={error} />;

  return (
    <FadeIn>
      <div className="space-y-4">
        <h1 className="text-2xl font-bold text-gray-900">Bookings</h1>
        <StaggeredList>
          {bookings?.map(booking => (
            <BookingCard key={booking.id} booking={booking} />
          ))}
        </StaggeredList>
      </div>
    </FadeIn>
  );
}
```

### API Service with TanStack Query
```tsx
// features/bookings/api/bookingsApi.ts
import { apiClient } from '@/lib/api';

export const bookingsApi = {
  getAll: async (): Promise<Booking[]> =>
    apiClient.get('/bookings'),

  getById: async (id: string): Promise<Booking> =>
    apiClient.get(`/bookings/${id}`),

  create: async (data: CreateBookingRequest): Promise<Booking> =>
    apiClient.post('/bookings', data),

  update: async (id: string, data: UpdateBookingRequest): Promise<Booking> =>
    apiClient.put(`/bookings/${id}`, data),
};

// hooks/useBookingMutations.ts
export function useBookingMutations() {
  const queryClient = useQueryClient();

  const createMutation = useMutation({
    mutationFn: bookingsApi.create,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['bookings'] }),
  });

  return { createMutation };
}
```

### Form with React Hook Form + Zod
```tsx
// features/bookings/components/BookingForm.tsx
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';

const schema = z.object({
  customerId: z.string().uuid(),
  items: z.array(z.object({
    productId: z.string().uuid(),
    quantity: z.number().min(1).max(99),
    unitPrice: z.number().positive(),
  })).min(1).max(10),
});

type FormData = z.infer<typeof schema>;

export function BookingForm({ onSubmit }: { onSubmit: (data: FormData) => void }) {
  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm<FormData>({
    resolver: zodResolver(schema),
  });

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
      <div>
        <Input {...register('customerId')} label="Customer" error={errors.customerId} />
      </div>
      <Button type="submit" loading={isSubmitting}>
        Create Booking
      </Button>
    </form>
  );
}
```

---

## UI COMPONENT LIBRARY

### Button (with Framer Motion)
```tsx
// components/ui/Button.tsx
import { motion } from 'framer-motion';

interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: 'primary' | 'secondary' | 'danger' | 'ghost';
  size?: 'sm' | 'md' | 'lg';
  loading?: boolean;
}

export function Button({
  variant = 'primary',
  size = 'md',
  loading,
  children,
  className,
  disabled,
  ...props
}: ButtonProps) {
  const variants = {
    primary: 'bg-blue-600 text-white hover:bg-blue-700 focus:ring-blue-500',
    secondary: 'bg-gray-100 text-gray-900 hover:bg-gray-200 focus:ring-gray-500',
    danger: 'bg-red-600 text-white hover:bg-red-700 focus:ring-red-500',
    ghost: 'text-gray-600 hover:bg-gray-100 focus:ring-gray-500',
  };

  const sizes = {
    sm: 'px-3 py-1.5 text-sm',
    md: 'px-4 py-2 text-base',
    lg: 'px-6 py-3 text-lg',
  };

  return (
    <motion.button
      whileHover={{ scale: 1.02 }}
      whileTap={{ scale: 0.98 }}
      className={cn(
        'inline-flex items-center justify-center font-medium rounded-lg',
        'transition-colors focus:outline-none focus:ring-2 focus:ring-offset-2',
        'disabled:opacity-50 disabled:cursor-not-allowed',
        variants[variant],
        sizes[size],
        className
      )}
      disabled={disabled || loading}
      {...props}
    >
      {loading ? <LoadingSpinner size="sm" className="mr-2" /> : null}
      {children}
    </motion.button>
  );
}
```

### Tailwind Config (Design System)
```js
// tailwind.config.js
module.exports = {
  content: ['./src/**/*.{ts,tsx}'],
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#eff6ff',
          500: '#3b82f6',
          600: '#2563eb',
          700: '#1d4ed8',
          900: '#1e3a8a',
        },
      },
      fontFamily: {
        sans: ['Inter', 'system-ui', 'sans-serif'],
      },
      animation: {
        'fade-in': 'fadeIn 0.5s ease-out',
        'slide-up': 'slideUp 0.3s ease-out',
      },
    },
  },
  plugins: [
    require('@tailwindcss/forms'),
    require('@tailwindcss/typography'),
  ],
};
```

---

## EF CORE + SQLITE CONFIGURATION

```csharp
// Infrastructure/Persistence/AppDbContext.cs
public class AppDbContext : DbContext
{
    public DbSet<Booking> Bookings => Set<Booking>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

// Infrastructure/Persistence/Configurations/BookingConfiguration.cs
public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Status).HasConversion<string>();
        builder.OwnsMany(b => b.Items, itemBuilder =>
        {
            itemBuilder.WithOwner().HasForeignKey("BookingId");
            itemBuilder.Property<Guid>("Id").ValueGeneratedOnAdd();
        });
    }
}

// Infrastructure/DependencyInjection.cs
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("Default")));
}

// WebApi/Program.cs
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
```

---

## PROGRAM.CS (COMPLETE SETUP)

```csharp
// WebApi/Program.cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();      // Application layer DI
builder.Services.AddInfrastructure(builder.Configuration); // Infrastructure layer DI

builder.Services.AddSerilog((_, cfg) => cfg.ReadFrom.Configuration(builder.Configuration));

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.MapBookingEndpoints();
app.MapScalarApiReference();

await app.Services.MigrateDatabaseAsync();

app.Run();

// Application/DependencyInjection.cs
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddMapster();
        return services;
    }
}
```

---

## FEATURE CREATION CHECKLIST

For each new feature, complete ALL items:

### 1. Domain Layer (`{Project}.Domain`)
- [ ] Aggregate Root with business logic
- [ ] Entities (if needed)
- [ ] Value Objects (if needed)
- [ ] Repository Interface
- [ ] Domain Events (if needed)

### 2. Application Layer (`{Project}.Application`)
- [ ] Command + Handler (writes)
- [ ] Query + Handler (reads)
- [ ] DTOs (Request/Response)
- [ ] Validator (FluentValidation)
- [ ] Mapper (Mapster)

### 3. Infrastructure Layer (`{Project}.Infrastructure`)
- [ ] Repository Implementation
- [ ] EF Core Configuration
- [ ] Database Migration

### 4. WebApi Layer (`{Project}.WebApi`)
- [ ] Minimal API Endpoints
- [ ] Error Handling
- [ ] API Documentation

### 5. Tests (TDD - Write FIRST!)
- [ ] Domain Unit Tests (aggregates, entities, value objects)
- [ ] Application Unit Tests (commands, queries)
- [ ] Integration Tests (API endpoints)

### 6. Frontend
- [ ] Types (TypeScript interfaces)
- [ ] API Service
- [ ] React Query Hooks
- [ ] Components (List, Form, Detail)
- [ ] Polish UI to visual excellence

### 7. Refactor
- [ ] Remove duplication
- [ ] Apply SOLID principles
- [ ] All tests still pass
- [ ] No further refactorings needed

---

## REMEMBER

**QUALITY OVER SPEED.** Every line of code must be production-ready. No shortcuts. No stubs. No "I'll implement this later." If you can't implement it fully, don't implement it at all.

**TDD IS NON-NEGOTIABLE.** Red → Green → Refactor. Every time. No exceptions.

**VISUAL EXCELLENCE IS MANDATORY.** The UI must be polished, modern, and delightful to use. No half-finished interfaces.

**REFACTOR UNTIL DONE.** Continue refactoring until the architecture is sound and no further improvements are needed around the changes you made.
