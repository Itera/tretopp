import { useState } from "react";
import { useNavigate } from "react-router";
import { TaskInput } from "../components/TaskInput";
import { MotivationLevelSelector, MotivationLevel } from "../components/MotivationLevelSelector";
import { SettingsPanel, SettingsState } from "../components/SettingsPanel";
import { Button } from "../components/ui/button";
import { Sheet, SheetContent, SheetTrigger } from "../components/ui/sheet";
import { Sparkles, Settings, HelpCircle } from "lucide-react";
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from "../components/ui/popover";

export function Home() {
  const navigate = useNavigate();
  const [task, setTask] = useState("");
  const [selectedLevel, setSelectedLevel] = useState<MotivationLevel | null>(null);
  const [settings, setSettings] = useState<SettingsState>({
    personality: "humorous",
    preferences: {
      facts: true,
      jokes: true,
      statistics: true,
      tips: true,
    },
  });

  const handleLevelSelect = (level: MotivationLevel) => {
    setSelectedLevel(level);
  };

  const handleGetMotivated = () => {
    if (task.trim() && selectedLevel) {
      navigate("/motivation", {
        state: {
          task,
          level: selectedLevel,
          personality: settings.personality,
        },
      });
    }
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
          <div className="flex items-center space-x-2">
            <Popover>
              <PopoverTrigger asChild>
                <Button variant="outline" size="icon">
                  <HelpCircle className="w-5 h-5" />
                </Button>
              </PopoverTrigger>
              <PopoverContent className="w-80">
                <div className="space-y-2">
                  <h4 className="font-semibold">Get Motivated. Stay Productive.</h4>
                  <p className="text-sm text-gray-600">
                    Boost your productivity with AI-powered motivation tailored to your task and style.
                    Whether you need action, humor, or wisdom - we've got you covered.
                  </p>
                </div>
              </PopoverContent>
            </Popover>
            <Sheet>
              <SheetTrigger asChild>
                <Button variant="outline" size="icon">
                  <Settings className="w-5 h-5" />
                </Button>
              </SheetTrigger>
              <SheetContent>
                <div className="mt-6">
                  <SettingsPanel settings={settings} onSettingsChange={setSettings} />
                </div>
              </SheetContent>
            </Sheet>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="container mx-auto px-4 py-8 max-w-6xl">
        <div className="space-y-6">
          {/* Input Section */}
          <div className="max-w-4xl mx-auto space-y-6">
            <MotivationLevelSelector selected={selectedLevel} onSelect={handleLevelSelect} />
            {selectedLevel && (
              <>
                <TaskInput value={task} onChange={setTask} />
                <div className="flex justify-center pt-2">
                  <Button
                    onClick={handleGetMotivated}
                    disabled={!task.trim()}
                    size="lg"
                    className="bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 px-12"
                  >
                    <Sparkles className="w-5 h-5 mr-2" />
                    Get Motivated!
                  </Button>
                </div>
              </>
            )}
          </div>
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
