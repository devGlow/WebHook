using Microsoft.EntityFrameworkCore;
using Webhooks.api.Models;

namespace Webhooks.api.Data
{
    internal sealed class WebhooksDbContext(DbContextOptions<WebhooksDbContext>options): DbContext(options)
    {
        public DbSet<Facture> Factures { get; set; }
        public DbSet<WebhookSubscription> WebhookSubscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Facture>(builder =>
            {
                builder.ToTable("factures");
                builder.HasKey(f => f.Id);

            });

            modelBuilder.Entity<WebhookSubscription>(builder =>
            {
                builder.ToTable("subscriptions", "webhooks");
                builder.HasKey(f => f.Id);

            });
        }

    }
}
