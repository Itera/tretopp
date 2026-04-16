import { motion } from "motion/react";
import { Card, CardContent, CardHeader } from "./ui/card";
import { Button } from "./ui/button";
import { Sparkles, Lightbulb, TrendingUp, Music, RotateCw } from "lucide-react";
import {
  Accordion,
  AccordionContent,
  AccordionItem,
  AccordionTrigger,
} from "./ui/accordion";

interface MotivationContent {
  quote: string;
  fact: string;
  visualSuggestion: string;
  audioSuggestion: string;
  wittyTip: string;
  emoji: string;
}

interface MotivationDisplayProps {
  content: MotivationContent;
  onTryAgain: () => void;
}

export function MotivationDisplay({ content, onTryAgain }: MotivationDisplayProps) {
  return (
    <motion.div
      initial={{ opacity: 0, y: 20 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.5 }}
      className="space-y-4"
    >
      {/* Main Quote Card - Always Visible */}
      <Card className="bg-gradient-to-br from-indigo-50 to-purple-50 border-2 border-indigo-200">
        <CardContent className="p-6">
          <div className="flex items-start space-x-4">
            <span className="text-5xl">{content.emoji}</span>
            <div className="flex-1">
              <p className="text-xl font-bold text-gray-900 leading-relaxed">
                {content.quote}
              </p>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Collapsible Details */}
      <Accordion type="multiple" className="space-y-2">
        {/* Relevant Fact */}
        <AccordionItem value="fact" className="bg-white border rounded-lg px-4">
          <AccordionTrigger>
            <div className="flex items-center space-x-2">
              <TrendingUp className="w-5 h-5 text-green-600" />
              <span className="font-semibold">Relevant Fact</span>
            </div>
          </AccordionTrigger>
          <AccordionContent>
            <p className="text-gray-700 pl-7">{content.fact}</p>
          </AccordionContent>
        </AccordionItem>

        {/* Visual Inspiration */}
        <AccordionItem value="visual" className="bg-white border rounded-lg px-4">
          <AccordionTrigger>
            <div className="flex items-center space-x-2">
              <Sparkles className="w-5 h-5 text-purple-600" />
              <span className="font-semibold">Visual Inspiration</span>
            </div>
          </AccordionTrigger>
          <AccordionContent>
            <p className="text-gray-700 pl-7">{content.visualSuggestion}</p>
          </AccordionContent>
        </AccordionItem>

        {/* Audio Boost */}
        <AccordionItem value="audio" className="bg-white border rounded-lg px-4">
          <AccordionTrigger>
            <div className="flex items-center space-x-2">
              <Music className="w-5 h-5 text-blue-600" />
              <span className="font-semibold">Audio Boost</span>
            </div>
          </AccordionTrigger>
          <AccordionContent>
            <p className="text-gray-700 pl-7">{content.audioSuggestion}</p>
          </AccordionContent>
        </AccordionItem>

        {/* Pro Tip */}
        <AccordionItem value="tip" className="bg-white border rounded-lg px-4">
          <AccordionTrigger>
            <div className="flex items-center space-x-2">
              <Lightbulb className="w-5 h-5 text-yellow-600" />
              <span className="font-semibold">Pro Tip</span>
            </div>
          </AccordionTrigger>
          <AccordionContent>
            <p className="text-gray-700 pl-7">{content.wittyTip}</p>
          </AccordionContent>
        </AccordionItem>
      </Accordion>

      {/* Action Button */}
      <div className="flex justify-center pt-2">
        <Button
          onClick={onTryAgain}
          size="lg"
          className="bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700"
        >
          <RotateCw className="w-4 h-4 mr-2" />
          Get Another Boost
        </Button>
      </div>
    </motion.div>
  );
}