import { Card, CardContent, CardHeader, CardTitle } from "./ui/card";
import { Label } from "./ui/label";
import { Switch } from "./ui/switch";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "./ui/select";

export type PersonalityType = "serious" | "humorous" | "technical" | "inspirational";

export interface ContentPreferences {
  facts: boolean;
  jokes: boolean;
  statistics: boolean;
  tips: boolean;
}

export interface SettingsState {
  personality: PersonalityType;
  preferences: ContentPreferences;
}

interface SettingsPanelProps {
  settings: SettingsState;
  onSettingsChange: (settings: SettingsState) => void;
}

export function SettingsPanel({ settings, onSettingsChange }: SettingsPanelProps) {
  const updatePersonality = (personality: PersonalityType) => {
    onSettingsChange({ ...settings, personality });
  };

  const updatePreference = (key: keyof ContentPreferences, value: boolean) => {
    onSettingsChange({
      ...settings,
      preferences: { ...settings.preferences, [key]: value },
    });
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>Settings</CardTitle>
      </CardHeader>
      <CardContent className="space-y-6">
        {/* Personality Type */}
        <div className="space-y-2">
          <Label>Personality Type</Label>
          <Select value={settings.personality} onValueChange={updatePersonality}>
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="serious">Serious</SelectItem>
              <SelectItem value="humorous">Humorous</SelectItem>
              <SelectItem value="technical">Technical</SelectItem>
              <SelectItem value="inspirational">Inspirational</SelectItem>
            </SelectContent>
          </Select>
        </div>

        {/* Content Preferences */}
        <div className="space-y-3">
          <Label>Content Preferences</Label>
          <div className="space-y-3">
            <div className="flex items-center justify-between">
              <Label htmlFor="facts" className="font-normal">Include Facts</Label>
              <Switch
                id="facts"
                checked={settings.preferences.facts}
                onCheckedChange={(checked) => updatePreference("facts", checked)}
              />
            </div>
            <div className="flex items-center justify-between">
              <Label htmlFor="jokes" className="font-normal">Include Jokes</Label>
              <Switch
                id="jokes"
                checked={settings.preferences.jokes}
                onCheckedChange={(checked) => updatePreference("jokes", checked)}
              />
            </div>
            <div className="flex items-center justify-between">
              <Label htmlFor="statistics" className="font-normal">Include Statistics</Label>
              <Switch
                id="statistics"
                checked={settings.preferences.statistics}
                onCheckedChange={(checked) => updatePreference("statistics", checked)}
              />
            </div>
            <div className="flex items-center justify-between">
              <Label htmlFor="tips" className="font-normal">Include Tips</Label>
              <Switch
                id="tips"
                checked={settings.preferences.tips}
                onCheckedChange={(checked) => updatePreference("tips", checked)}
              />
            </div>
          </div>
        </div>
      </CardContent>
    </Card>
  );
}
