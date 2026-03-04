using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Web_Api_01.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ApiDbContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
            };
});




var app = builder.Build();

// 在应用启动时执行数据库迁移
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    try
    {
        // 自动应用所有未执行的迁移
        await dbContext.Database.MigrateAsync();
        Console.WriteLine("✅ 数据库迁移已成功应用");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ 数据库迁移失败: {ex.Message}");
        throw; // 终止启动，避免在错误状态下运行
    }
}


// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseStaticFiles();
//身份验证
app.UseAuthentication();
//授权
app.UseAuthorization();

app.MapControllers();

app.Run();
