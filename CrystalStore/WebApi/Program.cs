using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
            builder =>
            {
                builder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
            });
});
builder.Services.AddScoped(typeof(IDal.IluckyDal), typeof(Dal.luckyDal));
builder.Services.AddScoped(typeof(IBll.IluckyBll), typeof(Bll.luckyBll));
//הזרקות למוצרים
builder.Services.AddScoped(typeof(IDal.IcustomerDal), typeof(Dal.CustomerDal));
builder.Services.AddScoped(typeof(IBll.ICustomerBll), typeof(Bll.CustomerBll));
//הזרקות למוצרים
builder.Services.AddScoped(typeof(IDal.IProductDal), typeof(Dal.ProductDal));
builder.Services.AddScoped(typeof(IBll.IProductBll), typeof(Bll.PtoductBll));
//הזרקות לקטגוריות
builder.Services.AddScoped(typeof(IDal.ICategoryDal), typeof(Dal.CategoryDal));
builder.Services.AddScoped(typeof(IBll.ICategoryBll), typeof(Bll.CategoryBll));
// הזרקות לחברות
builder.Services.AddScoped(typeof(IDal.ICompanyDal), typeof(Dal.CompanyDal));
builder.Services.AddScoped(typeof(IBll.ICompanyBll), typeof(Bll.CompanyBll));

builder.Services.AddDbContext<Dal.models.CrystalStoreContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("HomeConnection")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
