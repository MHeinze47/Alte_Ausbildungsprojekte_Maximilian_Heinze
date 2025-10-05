// Reverse Engineering mittels Package Manager Console:
// Befehl: scaffold-dbcontext "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=OnlineShoppingUebung;Integrated Security=True;" Microsoft.EntityFrameworkCore.SqlServer -UseDatabaseNames -ContextDir Data -OutputDir Models/Generated -ContextNamespace OnlineShopUebung.Data -Namespace OnlineShopUebung.Models 

using OnlineShopUebung.Data;
using OnlineShopUebung.Models;

using OnlineShoppingUebungContext context = new OnlineShoppingUebungContext();

