import { motion } from "motion/react";

export type MotivationLevel = "chuck-norris" | "developer" | "norwegian-king";

interface MotivationLevelSelectorProps {
  selected: MotivationLevel | null;
  onSelect: (level: MotivationLevel) => void;
}

const levels = [
  {
    id: "chuck-norris" as MotivationLevel,
    name: "Chuck Norris",
    emoji: "🦾",
    description: "Bold, action-oriented, humorous",
    color: "from-orange-500 to-red-600",
    borderColor: "border-orange-500",
    bgColor: "bg-orange-50",
    textColor: "text-orange-700",
    tier: "Free",
    tierLimit: "5 motivations/day",
  },
  {
    id: "developer" as MotivationLevel,
    name: "Developer/QA",
    emoji: "💻",
    description: "Technical, witty, code-focused",
    color: "from-blue-500 to-indigo-600",
    borderColor: "border-blue-500",
    bgColor: "bg-blue-50",
    textColor: "text-blue-700",
    tier: "Pro",
    tierLimit: "Unlimited",
  },
  {
    id: "norwegian-king" as MotivationLevel,
    name: "Kong Harald",
    emoji: "👑",
    description: "Regal, sophisticated wisdom",
    color: "from-yellow-500 to-amber-600",
    borderColor: "border-yellow-600",
    bgColor: "bg-yellow-50",
    textColor: "text-yellow-800",
    tier: "Enterprise",
    tierLimit: "Unlimited + Custom AI",
  },
];

export function MotivationLevelSelector({ selected, onSelect }: MotivationLevelSelectorProps) {
  return (
    <div className="space-y-3">
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {levels.map((level) => {
          const isSelected = selected === level.id;
          return (
            <motion.button
              key={level.id}
              onClick={() => onSelect(level.id)}
              whileHover={{ scale: 1.02 }}
              whileTap={{ scale: 0.98 }}
              className={`p-5 rounded-xl border-2 transition-all ${
                isSelected
                  ? `${level.borderColor} ${level.bgColor} shadow-lg`
                  : "border-gray-200 bg-white hover:border-gray-300"
              }`}
            >
              <div className="flex flex-col items-center text-center space-y-2">
                <span className="text-4xl">{level.emoji}</span>
                <h3 className={`font-bold ${isSelected ? level.textColor : "text-gray-900"}`}>
                  {level.name}
                </h3>
                <p className="text-xs text-gray-600">{level.description}</p>
                <div className="pt-2 border-t border-gray-200 w-full mt-2">
                  <p className="text-xs font-semibold text-gray-700">{level.tier}</p>
                  <p className="text-xs text-gray-500">{level.tierLimit}</p>
                </div>
              </div>
            </motion.button>
          );
        })}
      </div>
    </div>
  );
}