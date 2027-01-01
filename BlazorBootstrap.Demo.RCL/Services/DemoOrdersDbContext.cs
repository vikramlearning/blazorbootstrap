using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BlazorBootstrap.Demo.RCL.Services;

/// <summary>
/// The sample orders as an EF Core database, for the demo that runs a filter as a query. It lives in memory, so it works in the browser too.
/// </summary>
public sealed class DemoOrdersDbContext : DbContext
{
    #region Fields and Constants

    private static readonly IgnoreCaseInterceptor ignoreCase = new();

    private static readonly SemaphoreSlim seedLock = new(1, 1);

    #endregion

    #region Constructors and Finalizers

    private DemoOrdersDbContext(DbContextOptions<DemoOrdersDbContext> options) : base(options) { }

    #endregion

    #region Methods

    #region Public Methods

    /// <summary>
    /// Opens the database and adds the sample orders the first time.
    /// </summary>
    /// <param name="orderCount">The number of orders to add. Without it, the database holds the short list of <see cref="DemoOrder.GetAll" />.</param>
    /// <param name="name">The name of the database, for a demo that changes its orders and so needs a database of its own.</param>
    public static async Task<DemoOrdersDbContext> CreateAsync(int? orderCount = null, string name = "advanced-filter-demo")
    {
        var context = new DemoOrdersDbContext(new DbContextOptionsBuilder<DemoOrdersDbContext>().UseInMemoryDatabase(name).AddInterceptors(ignoreCase).Options);

        await seedLock.WaitAsync();

        try
        {
            if (!await context.Orders.AnyAsync())
            {
                context.Orders.AddRange(orderCount is { } count ? DemoOrder.GetMany(count) : DemoOrder.GetAll());
                await context.SaveChangesAsync();
                context.ChangeTracker.Clear();
            }
        }
        finally
        {
            seedLock.Release();
        }

        return context;
    }

    #endregion

    #endregion

    #region Properties, Indexers

    public DbSet<DemoOrder> Orders => Set<DemoOrder>();

    #endregion

    #region Nested Types

    /// <summary>
    /// Compares text without regard to letter case, as SQL Server does by default. The in-memory database has no such setting, so a
    /// visitor who types "london" would find nothing. An app with a real database does not need this.
    /// </summary>
    private sealed class IgnoreCaseInterceptor : ExpressionVisitor, IQueryExpressionInterceptor
    {
        #region Methods

        #region Protected Override Methods

        protected override Expression VisitBinary(BinaryExpression node) =>
            node.NodeType is (ExpressionType.Equal or ExpressionType.NotEqual) && node.Left.Type == typeof(string) && node.Left is not ConstantExpression && node.Right is not ConstantExpression
                ? Expression.MakeBinary(node.NodeType, ToLower(Visit(node.Left)), ToLower(Visit(node.Right)))
                : base.VisitBinary(node);

        protected override Expression VisitMethodCall(MethodCallExpression node) =>
            node.Object?.Type == typeof(string) && node.Method.Name is (nameof(string.Contains) or nameof(string.StartsWith) or nameof(string.EndsWith)) && node.Arguments is [{ } text] && text.Type == typeof(string)
                ? Expression.Call(ToLower(Visit(node.Object)!), node.Method, ToLower(Visit(text)))
                : base.VisitMethodCall(node);

        #endregion

        #region Public Methods

        public Expression QueryCompilationStarting(Expression queryExpression, QueryExpressionEventData eventData) => Visit(queryExpression);

        #endregion

        #region Private Methods

        private static Expression ToLower(Expression text) => Expression.Call(text, typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!);

        #endregion

        #endregion
    }

    #endregion
}
