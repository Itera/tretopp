import { MotivationLevel } from "../components/MotivationLevelSelector";
import { PersonalityType } from "../components/SettingsPanel";

interface MotivationContent {
  quote: string;
  fact: string;
  visualSuggestion: string;
  audioSuggestion: string;
  wittyTip: string;
  emoji: string;
}

const chuckNorrisMotivations = [
  {
    quote: "When Chuck Norris does {task}, the task completes itself out of respect.",
    fact: "Studies show that 94% of people feel more motivated when they channel their inner action hero.",
    visualSuggestion: "Picture yourself in slow motion, sunglasses on, walking away from an explosion.",
    audioSuggestion: "Epic action movie soundtrack - something with explosions and guitars.",
    wittyTip: "Remember: Chuck Norris doesn't do push-ups. He pushes the Earth down. You've got this!",
    emoji: "🦾",
  },
  {
    quote: "Chuck Norris doesn't need motivation for {task}. {task} needs motivation to handle Chuck Norris.",
    fact: "Action-oriented thinking can boost productivity by up to 40% according to recent studies.",
    visualSuggestion: "Visualize yourself as an unstoppable force of nature.",
    audioSuggestion: "High-energy rock or metal - Metallica, AC/DC, or similar.",
    wittyTip: "If Chuck Norris can roundhouse kick procrastination, so can you!",
    emoji: "💪",
  },
];

const developerMotivations = [
  {
    quote: "// TODO: {task}\n// Status: SHIPPING TO PRODUCTION 🚀",
    fact: "Fun fact: 73% of developers report feeling motivated when they think of their work as 'pushing to production.'",
    visualSuggestion: "Imagine your IDE with zero compilation errors and all tests passing.",
    audioSuggestion: "Lo-fi hip hop beats - the developer's soundtrack of choice.",
    wittyTip: "console.log('You can do it!'); // No semicolon wars here, just motivation.",
    emoji: "💻",
  },
  {
    quote: "if (motivation === 'low') { this.execute('{task}'); } // Works every time.",
    fact: "Developers who break tasks into smaller chunks are 3x more likely to complete them.",
    visualSuggestion: "Picture that satisfying green checkmark when all tests pass.",
    audioSuggestion: "Synthwave or electronic - perfect for deep focus sessions.",
    wittyTip: "Remember: It's not a bug, it's an undocumented feature. Now go crush that {task}!",
    emoji: "🔧",
  },
];

const norwegianKingMotivations = [
  {
    quote: "A wise monarch knows that {task} is not a burden, but an opportunity to demonstrate excellence.",
    fact: "Nordic leadership studies show that sustainable motivation comes from purpose and dignity.",
    visualSuggestion: "Envision yourself atop a fjord, overlooking your domain with confidence.",
    audioSuggestion: "Nordic folk music or classical compositions - Grieg's 'Morning Mood' perhaps.",
    wittyTip: "The Vikings didn't conquer by procrastinating. Channel that Nordic determination!",
    emoji: "👑",
  },
  {
    quote: "In the kingdom of productivity, {task} is thy noble quest. Proceed with honor.",
    fact: "Research shows that framing tasks as noble pursuits increases completion rates by 35%.",
    visualSuggestion: "Picture yourself wearing a crown, making decisions with regal wisdom.",
    audioSuggestion: "Epic orchestral music - think Game of Thrones or Lord of the Rings.",
    wittyTip: "A crown is merely a hat that lets the rain in. But your achievements? Those are eternal.",
    emoji: "⚔️",
  },
  {
    quote: "Kong Harald reminds us: {task} is an act of service to your kingdom of goals.",
    fact: "Norwegian work-life balance principles show that purposeful action beats burnout every time.",
    visualSuggestion: "See yourself standing strong like a Norwegian king - dignified, determined, unstoppable.",
    audioSuggestion: "Edvard Grieg's 'Peer Gynt Suite' - the sound of Norwegian majesty.",
    wittyTip: "Even kings take coffee breaks. But they always return to complete their quests!",
    emoji: "👑",
  },
];

function getRandomItem<T>(array: T[]): T {
  return array[Math.floor(Math.random() * array.length)];
}

function personalizeContent(
  content: MotivationContent,
  task: string,
  personality: PersonalityType
): MotivationContent {
  let quote = content.quote.replace(/{task}/g, task || "this challenge");
  let wittyTip = content.wittyTip.replace(/{task}/g, task || "this challenge");

  // Adjust based on personality
  if (personality === "serious") {
    quote = quote.replace(/!/g, ".").replace(/🚀/g, "");
  } else if (personality === "humorous") {
    // Already humorous by default
  } else if (personality === "technical") {
    // Add more technical language if developer level
  } else if (personality === "inspirational") {
    // Keep it inspirational
  }

  return {
    ...content,
    quote,
    wittyTip,
  };
}

export function generateMotivation(
  task: string,
  level: MotivationLevel,
  personality: PersonalityType
): MotivationContent {
  let baseContent: MotivationContent;

  switch (level) {
    case "chuck-norris":
      baseContent = getRandomItem(chuckNorrisMotivations);
      break;
    case "developer":
      baseContent = getRandomItem(developerMotivations);
      break;
    case "norwegian-king":
      baseContent = getRandomItem(norwegianKingMotivations);
      break;
  }

  return personalizeContent(baseContent, task, personality);
}