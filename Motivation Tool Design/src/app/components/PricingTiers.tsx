import { Card, CardContent, CardHeader, CardTitle } from "./ui/card";
import { Check } from "lucide-react";
import { Badge } from "./ui/badge";

export function PricingTiers() {
  const tiers = [
    {
      name: "Free",
      price: "0",
      limit: "5 motivations/day",
      features: ["Basic motivation levels", "Standard content", "Community support"],
      badge: null,
    },
    {
      name: "Pro",
      price: "9",
      limit: "Unlimited",
      features: [
        "Unlimited motivations",
        "Custom motivators",
        "Priority content",
        "Advanced analytics",
      ],
      badge: "Popular",
    },
    {
      name: "Enterprise",
      price: "Custom",
      limit: "Unlimited",
      features: [
        "Custom AI models",
        "API integration",
        "Team collaboration",
        "Dedicated support",
        "White-label options",
      ],
      badge: null,
    },
  ];

  return (
    <div className="space-y-4">
      <h2 className="text-2xl font-bold text-center">Pricing Tiers</h2>
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        {tiers.map((tier) => (
          <Card key={tier.name} className="relative">
            {tier.badge && (
              <Badge className="absolute -top-3 left-1/2 -translate-x-1/2 bg-gradient-to-r from-indigo-600 to-purple-600">
                {tier.badge}
              </Badge>
            )}
            <CardHeader className="text-center pb-4">
              <CardTitle>{tier.name}</CardTitle>
              <div className="mt-2">
                {tier.price === "Custom" ? (
                  <p className="text-2xl font-bold">Custom Pricing</p>
                ) : (
                  <div>
                    <span className="text-3xl font-bold">${tier.price}</span>
                    <span className="text-gray-600">/month</span>
                  </div>
                )}
              </div>
              <p className="text-sm text-gray-600 mt-1">{tier.limit}</p>
            </CardHeader>
            <CardContent>
              <ul className="space-y-2">
                {tier.features.map((feature, index) => (
                  <li key={index} className="flex items-start space-x-2">
                    <Check className="w-5 h-5 text-green-600 flex-shrink-0 mt-0.5" />
                    <span className="text-sm text-gray-700">{feature}</span>
                  </li>
                ))}
              </ul>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
