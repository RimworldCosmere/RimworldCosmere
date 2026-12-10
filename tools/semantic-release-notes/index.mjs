import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { generateNotes as generateCommitList } from '@semantic-release/release-notes-generator';

/** Returns the notes written for the release in `.github/release-notes/<version>.md`, or the commit list when there are none. */
export async function generateNotes(pluginConfig, context) {
  const written = join(context.cwd, '.github/release-notes', `${context.nextRelease.version}.md`);

  if (existsSync(written)) return readFileSync(written, 'utf8').trim();

  return generateCommitList(pluginConfig, context);
}
