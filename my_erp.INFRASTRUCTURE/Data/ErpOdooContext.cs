using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using my_erp.DOMAIN.my_erp.DOMAIN.Entities;
namespace my_erp.INFRASTRUCTURE;

public partial class ErpOdooContext : DbContext
{
    public ErpOdooContext()
    {
    }

    public ErpOdooContext(DbContextOptions<ErpOdooContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MrpBom> MrpBoms { get; set; }

    public virtual DbSet<MrpBomLine> MrpBomLines { get; set; }

    public virtual DbSet<MrpProduction> MrpProductions { get; set; }

    public virtual DbSet<MrpWorkorder> MrpWorkorders { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    public virtual DbSet<ProductProduct> ProductProducts { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<PurchaseOrderLine> PurchaseOrderLines { get; set; }

    public virtual DbSet<ResCompany> ResCompanies { get; set; }

    public virtual DbSet<ResPartner> ResPartners { get; set; }

    public virtual DbSet<ResUser> ResUsers { get; set; }

    public virtual DbSet<SaleOrder> SaleOrders { get; set; }

    public virtual DbSet<SaleOrderLine> SaleOrderLines { get; set; }

    public virtual DbSet<StockLocation> StockLocations { get; set; }

    public virtual DbSet<StockMove> StockMoves { get; set; }

    public virtual DbSet<StockQuant> StockQuants { get; set; }

    public virtual DbSet<VwInventoryReport> VwInventoryReports { get; set; }

    public virtual DbSet<VwSalesPerformance> VwSalesPerformances { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-FAHRI\\SQLEXPRESS;Database=erp_odoo;User=sa;Password=Fahri@2024!;TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MrpBom>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__mrp_bom__3213E83F162694BC");

            entity.ToTable("mrp_bom");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Code)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductQty)
                .HasDefaultValue(1m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("product_qty");
            entity.Property(e => e.ProductUomId).HasColumnName("product_uom_id");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("normal")
                .HasColumnName("type");

            entity.HasOne(d => d.Product).WithMany(p => p.MrpBoms)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_bom_product");
        });

        modelBuilder.Entity<MrpBomLine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__mrp_bom___3213E83F2F87585C");

            entity.ToTable("mrp_bom_line");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BomId).HasColumnName("bom_id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.OperationId).HasColumnName("operation_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductQty)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("product_qty");
            entity.Property(e => e.ProductUomId).HasColumnName("product_uom_id");

            entity.HasOne(d => d.Bom).WithMany(p => p.MrpBomLines)
                .HasForeignKey(d => d.BomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_bom_line_bom");

            entity.HasOne(d => d.Product).WithMany(p => p.MrpBomLines)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_bom_line_product");
        });

        modelBuilder.Entity<MrpProduction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__mrp_prod__3213E83FBEA881C5");

            entity.ToTable("mrp_production");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BomId).HasColumnName("bom_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.DateFinished)
                .HasColumnType("datetime")
                .HasColumnName("date_finished");
            entity.Property(e => e.DatePlannedFinished)
                .HasColumnType("datetime")
                .HasColumnName("date_planned_finished");
            entity.Property(e => e.DatePlannedStart)
                .HasColumnType("datetime")
                .HasColumnName("date_planned_start");
            entity.Property(e => e.DateStart)
                .HasColumnType("datetime")
                .HasColumnName("date_start");
            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductQty)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("product_qty");
            entity.Property(e => e.ProductUomId).HasColumnName("product_uom_id");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("draft")
                .HasColumnName("state");

            entity.HasOne(d => d.Bom).WithMany(p => p.MrpProductions)
                .HasForeignKey(d => d.BomId)
                .HasConstraintName("fk_mrp_production_bom");

            entity.HasOne(d => d.Product).WithMany(p => p.MrpProductions)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mrp_production_product");
        });

        modelBuilder.Entity<MrpWorkorder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__mrp_work__3213E83F884CA53D");

            entity.ToTable("mrp_workorder");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.DateFinished)
                .HasColumnType("datetime")
                .HasColumnName("date_finished");
            entity.Property(e => e.DatePlannedFinished)
                .HasColumnType("datetime")
                .HasColumnName("date_planned_finished");
            entity.Property(e => e.DatePlannedStart)
                .HasColumnType("datetime")
                .HasColumnName("date_planned_start");
            entity.Property(e => e.DateStart)
                .HasColumnType("datetime")
                .HasColumnName("date_start");
            entity.Property(e => e.Duration)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("duration");
            entity.Property(e => e.DurationExpected)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("duration_expected");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductionId).HasColumnName("production_id");
            entity.Property(e => e.QtyProduced)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("qty_produced");
            entity.Property(e => e.QtyProducing)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("qty_producing");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("pending")
                .HasColumnName("state");

            entity.HasOne(d => d.Production).WithMany(p => p.MrpWorkorders)
                .HasForeignKey(d => d.ProductionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_workorder_production");
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__product___3213E83F0AFBF2C3");

            entity.ToTable("product_category");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.ParentId).HasColumnName("parent_id");
        });

        modelBuilder.Entity<ProductProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__product___3213E83F1A23A0CB");

            entity.ToTable("product_product");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.Barcode)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("barcode");
            entity.Property(e => e.CategId).HasColumnName("categ_id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.DefaultCode)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("default_code");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Tracking)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("none")
                .HasColumnName("tracking");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("consu")
                .HasColumnName("type");
            entity.Property(e => e.UomId).HasColumnName("uom_id");
            entity.Property(e => e.UomPoId).HasColumnName("uom_po_id");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__purchase__3213E83F377A0972");

            entity.ToTable("purchase_order");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AmountTotal)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("amount_total");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.CreateUid).HasColumnName("create_uid");
            entity.Property(e => e.DateOrder)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("date_order");
            entity.Property(e => e.DatePlanned)
                .HasColumnType("datetime")
                .HasColumnName("date_planned");
            entity.Property(e => e.InvoiceStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("no")
                .HasColumnName("invoice_status");
            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.PartnerId).HasColumnName("partner_id");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("draft")
                .HasColumnName("state");
            entity.Property(e => e.WriteDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("write_date");

            entity.HasOne(d => d.Partner).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.PartnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_purchase_order_partner");
        });

        modelBuilder.Entity<PurchaseOrderLine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__purchase__3213E83F8D5E28C8");

            entity.ToTable("purchase_order_line");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.DatePlanned)
                .HasColumnType("datetime")
                .HasColumnName("date_planned");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.PriceSubtotal)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("price_subtotal");
            entity.Property(e => e.PriceUnit)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("price_unit");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductQty)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("product_qty");
            entity.Property(e => e.ProductUom).HasColumnName("product_uom");
            entity.Property(e => e.QtyInvoiced)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("qty_invoiced");
            entity.Property(e => e.QtyReceived)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("qty_received");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("state");

            entity.HasOne(d => d.Order).WithMany(p => p.PurchaseOrderLines)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_pol_order");

            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseOrderLines)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_pol_product");
        });

        modelBuilder.Entity<ResCompany>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__res_comp__3213E83FE0E3A42C");

            entity.ToTable("res_company");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.PartnerId).HasColumnName("partner_id");
        });

        modelBuilder.Entity<ResPartner>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__res_part__3213E83F0F3B0484");

            entity.ToTable("res_partner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.City)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.Customer)
                .HasDefaultValue(false)
                .HasColumnName("customer");
            entity.Property(e => e.Email)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(32)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.Street)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("street");
            entity.Property(e => e.Supplier)
                .HasDefaultValue(false)
                .HasColumnName("supplier");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("contact")
                .HasColumnName("type");
        });

        modelBuilder.Entity<ResUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__res_user__3213E83F4B6B5461");

            entity.ToTable("res_users");

            entity.HasIndex(e => e.Login, "UQ__res_user__7838F2725990A278").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.Login)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("login");
            entity.Property(e => e.PartnerId).HasColumnName("partner_id");
            entity.Property(e => e.Password)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.WriteDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("write_date");
        });

        modelBuilder.Entity<SaleOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__sale_ord__3213E83F0B0B300C");

            entity.ToTable("sale_order");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AmountTax)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("amount_tax");
            entity.Property(e => e.AmountTotal)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("amount_total");
            entity.Property(e => e.AmountUntaxed)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("amount_untaxed");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.CreateUid).HasColumnName("create_uid");
            entity.Property(e => e.DateOrder)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("date_order");
            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.PartnerId).HasColumnName("partner_id");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("draft")
                .HasColumnName("state");
            entity.Property(e => e.ValidityDate)
                .HasColumnType("datetime")
                .HasColumnName("validity_date");
            entity.Property(e => e.WriteDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("write_date");

            entity.HasOne(d => d.Partner).WithMany(p => p.SaleOrders)
                .HasForeignKey(d => d.PartnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sale_order_partner");
        });

        modelBuilder.Entity<SaleOrderLine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__sale_ord__3213E83FACC80047");

            entity.ToTable("sale_order_line");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.PriceSubtotal)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("price_subtotal");
            entity.Property(e => e.PriceTax)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("price_tax");
            entity.Property(e => e.PriceUnit)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("price_unit");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductUom).HasColumnName("product_uom");
            entity.Property(e => e.ProductUomQty)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("product_uom_qty");
            entity.Property(e => e.QtyDelivered)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("qty_delivered");
            entity.Property(e => e.QtyInvoiced)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("qty_invoiced");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("state");

            entity.HasOne(d => d.Order).WithMany(p => p.SaleOrderLines)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sol_order");

            entity.HasOne(d => d.Product).WithMany(p => p.SaleOrderLines)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sol_product");
        });

        modelBuilder.Entity<StockLocation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__stock_lo__3213E83FFB854F95");

            entity.ToTable("stock_location");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValue(true)
                .HasColumnName("active");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.ReturnLocation)
                .HasDefaultValue(false)
                .HasColumnName("return_location");
            entity.Property(e => e.ScrapLocation)
                .HasDefaultValue(false)
                .HasColumnName("scrap_location");
            entity.Property(e => e.Usage)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("internal")
                .HasColumnName("usage");
        });

        modelBuilder.Entity<StockMove>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__stock_mo__3213E83F5B36D628");

            entity.ToTable("stock_move");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("date");
            entity.Property(e => e.DateExpected)
                .HasColumnType("datetime")
                .HasColumnName("date_expected");
            entity.Property(e => e.LocationDestId).HasColumnName("location_dest_id");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.MoveType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("direct")
                .HasColumnName("move_type");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Origin)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("origin");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductUom).HasColumnName("product_uom");
            entity.Property(e => e.ProductUomQty)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("product_uom_qty");
            entity.Property(e => e.QuantityDone)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("quantity_done");
            entity.Property(e => e.Reference)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("reference");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("draft")
                .HasColumnName("state");

            entity.HasOne(d => d.Product).WithMany(p => p.StockMoves)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_stock_move_product");
        });

        modelBuilder.Entity<StockQuant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__stock_qu__3213E83FF7AEA8E0");

            entity.ToTable("stock_quant");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.InDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("in_date");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.LotId).HasColumnName("lot_id");
            entity.Property(e => e.PackageId).HasColumnName("package_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("quantity");
            entity.Property(e => e.ReservedQuantity)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("reserved_quantity");

            entity.HasOne(d => d.Location).WithMany(p => p.StockQuants)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_stock_quant_location");

            entity.HasOne(d => d.Product).WithMany(p => p.StockQuants)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_stock_quant_product");
        });

        modelBuilder.Entity<VwInventoryReport>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_inventory_report");

            entity.Property(e => e.AvailableQuantity)
                .HasColumnType("decimal(16, 3)")
                .HasColumnName("available_quantity");
            entity.Property(e => e.DefaultCode)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("default_code");
            entity.Property(e => e.LocationName)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("location_name");
            entity.Property(e => e.ProductName)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("product_name");
            entity.Property(e => e.Quantity)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("quantity");
            entity.Property(e => e.ReservedQuantity)
                .HasColumnType("decimal(15, 3)")
                .HasColumnName("reserved_quantity");
        });

        modelBuilder.Entity<VwSalesPerformance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_sales_performance");

            entity.Property(e => e.AmountTotal)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("amount_total");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(128)
                .IsUnicode(false)
                .HasColumnName("customer_name");
            entity.Property(e => e.DateOrder)
                .HasColumnType("datetime")
                .HasColumnName("date_order");
            entity.Property(e => e.LineCount).HasColumnName("line_count");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(64)
                .IsUnicode(false)
                .HasColumnName("order_number");
            entity.Property(e => e.State)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("state");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
