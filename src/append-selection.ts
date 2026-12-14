import { execFile } from "node:child_process";
import { join } from "node:path";
import { promisify } from "node:util";
import {
  Clipboard,
  environment,
  getFrontmostApplication,
  getSelectedFinderItems,
  getSelectedText,
  showHUD,
} from "@raycast/api";

const runFileClipboard = promisify(execFile);

export default async function appendSelection() {
  const app = await getFrontmostApplication().catch(() => undefined);
  if (app?.bundleId === "com.apple.finder") {
    await appendFinderSelection();
    return;
  }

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

  const joined = clipboardText
    ? clipboardText.trimEnd() + selection.trimStart()
    : selection;

  try {
    await Clipboard.copy(joined);
  } catch {
    await showHUD("Couldn’t write to the clipboard");
    return;
  }

  await showHUD("Copied to clipboard · ⌘V to paste");
}

async function appendFinderSelection() {
  const items = await getSelectedFinderItems().catch(() => []);
  if (items.length === 0) {
    await showHUD("Select files or folders in Finder and try again");
    return;
  }

  try {
    const helper = join(environment.assetsPath, "append-file-clipboard");
    await runFileClipboard(helper, items.map(({ path }) => path), { timeout: 5000 });
  } catch {
    await showHUD("Couldn’t update the file clipboard · try again");
    return;
  }

  await showHUD("Files copied · ⌘V to paste in Finder");
}
