using Contracts;
using Meilisearch;
using SearchService.Models;

namespace SearchService.Handlers;

public class BidPlacedHandler
{
    public async Task Handle(BidPlaced message, MeilisearchClient client)
    {           
        var auction = await client.Index("items").GetDocumentAsync<Item>(message.AuctionId) ?? throw new InvalidOperationException("Auction not found");

        if (message.BidStatus.Contains("Accepted") && message.Amount > auction.CurrentHighBid)
        {
            auction.CurrentHighBid = message.Amount;
        }
        
        await client.Index("items").UpdateDocumentsAsync([auction]);
    }
}