import { Clipboard, getPreferenceValues, getSelectedText, showHUD } from "@raycast/api";

const separators = {
  newline: "\n",
  blankLine: "\n\n",
  space: " ",
  none: "",
};

export default async function appendSelection() {
  // Read the base first because Raycast may use the clipboard to get the selection.
  let clipboardText: string | undefined;
  try {
    clipboardText = await Clipboard.readText();
  } catch {
    await showHUD("Couldn’t read the clipboard");
    return;
  }

  let selection: string;
  try {
    selection = await getSelectedText();
  } catch {
    await showHUD("Select text in the active app and try again");
    return;
  }

  if (selection.length === 0) {
    await showHUD("Select text in the active app and try again");
    return;
  }

  const { separator } = getPreferenceValues<{ separator: keyof typeof separators }>();
  const joined = clipboardText
    ? clipboardText + (separators[separator] ?? separators.newline) + selection
    : selection;

  try {
    await Clipboard.copy(joined);
  } catch {
    await showHUD("Couldn’t write to the clipboard");
    return;
  }

  await showHUD("Copied to clipboard · ⌘V to paste");
}
