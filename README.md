# PriceWatcher
### Goal
For each URL, fetch the page, pull out the price, compare it with the last saved price, notify if something changed, then save the new price.

```mermaid
flowchart LR
    W[Watchlist] --> C[PriceCheckRunner]
    C -->|GET url| P[ProductPageClient]
    P -->|html| E[ProductExtractor]
    E -->|ProductSnapshot| C
    C -->|previous?| S[IPriceStore<br/>json file]
    C --> D[PriceChangeDetector]
    D -->|PriceChange| N[INotifier<br/>console first]
    C -->|save current| S
  
```