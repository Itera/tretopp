import { Textarea } from "./ui/textarea";
import { Label } from "./ui/label";

interface TaskInputProps {
  value: string;
  onChange: (value: string) => void;
  maxLength?: number;
}

export function TaskInput({ value, onChange, maxLength = 200 }: TaskInputProps) {
  return (
    <div className="space-y-2">
      <Label htmlFor="task-input">What do you need motivation for?</Label>
      <Textarea
        id="task-input"
        placeholder="Tell us what you need motivation for..."
        value={value}
        onChange={(e) => onChange(e.target.value)}
        maxLength={maxLength}
        className="min-h-[100px] resize-none"
      />
      <div className="text-sm text-gray-500 text-right">
        {value.length}/{maxLength}
      </div>
    </div>
  );
}
