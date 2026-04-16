import { useLocation, useNavigate } from "react-router";
import { MotivationDisplay } from "../components/MotivationDisplay";
import { Button } from "../components/ui/button";
import { ArrowLeft, Sparkles } from "lucide-react";
import { generateMotivation } from "../utils/motivationGenerator";
import type { MotivationLevel } from "../components/MotivationLevelSelector";

export function MotivationResult() {
  const location = useLocation();
  const navigate = useNavigate();
  
  const { task, level, personality } = location.state || {};

  // If no state, redirect back to home
  if (!task || !level) {
    navigate("/");
    return null;
  }

  const motivationContent = generateMotivation(task, level as MotivationLevel, personality);

  const handleTryAgain = () => {
    navigate("/");
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-white to-indigo-50">
      {/* Header */}
      <header className="border-b bg-white/80 backdrop-blur-sm sticky top-0 z-50">
        <div className="container mx-auto px-4 py-4 flex items-center justify-between">
          <div className="flex items-center space-x-2">
            <Sparkles className="w-8 h-8 text-indigo-600" />
            <h1 className="text-2xl font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
              HuMotivatoren
            </h1>
          </div>
          <Button 
            variant="outline" 
            onClick={() => navigate("/")}
            className="flex items-center space-x-2"
          >
            <ArrowLeft className="w-4 h-4" />
            <span>Back to Home</span>
          </Button>
        </div>
      </header>

      {/* Main Content */}
      <main className="container mx-auto px-4 py-8 max-w-6xl">
        <div className="max-w-4xl mx-auto">
          <div className="mb-4 p-4 bg-white/60 rounded-lg border">
            <p className="text-sm text-gray-600">Your Task:</p>
            <p className="font-semibold text-gray-900">{task}</p>
          </div>
          <MotivationDisplay content={motivationContent} onTryAgain={handleTryAgain} />
        </div>
      </main>

      {/* Footer */}
      <footer className="border-t bg-white/80 backdrop-blur-sm mt-8">
        <div className="container mx-auto px-4 py-4">
          <p className="text-center text-sm text-gray-600">
            Powered by Itera &bull; Motivation meets Innovation
          </p>
        </div>
      </footer>
    </div>
  );
}
