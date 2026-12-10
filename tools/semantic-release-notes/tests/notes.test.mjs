import test from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, mkdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { generateNotes } from '../index.mjs';

function release(version, { writtenFor, written = '' } = {}) {
  const cwd = mkdtempSync(join(tmpdir(), 'release-notes-'));

  if (writtenFor) {
    mkdirSync(join(cwd, '.github/release-notes'), { recursive: true });
    writeFileSync(join(cwd, '.github/release-notes', `${writtenFor}.md`), written);
  }

  return {
    cwd,
    commits: [{ hash: 'a1b2c3d4e5f6a7b8c9d0e1f2a3b4c5d6e7f8a9b0', message: 'feat(core): add the codex window' }],
    lastRelease: { gitTag: '1.6.27' },
    nextRelease: { version, gitTag: version },
    options: { repositoryUrl: 'https://github.com/RimworldCosmere/RimworldCosmere.git' },
  };
}

test('a release with written notes publishes them instead of the commit list', async () => {
  const notes = await generateNotes({}, release('2.0.0', { writtenFor: '2.0.0', written: '# 2.0.0\n\nRoshar is new.\n' }));

  assert.equal(notes, '# 2.0.0\n\nRoshar is new.');
});

test('a release without written notes publishes the commit list', async () => {
  const notes = await generateNotes({}, release('2.0.1'));

  assert.match(notes, /add the codex window/);
  assert.match(notes, /compare\/1\.6\.27\.\.\.2\.0\.1/);
});

test('notes written for another version are left alone', async () => {
  const notes = await generateNotes({}, release('2.0.1', { writtenFor: '2.0.0', written: 'Roshar is new.' }));

  assert.match(notes, /add the codex window/);
  assert.doesNotMatch(notes, /Roshar is new/);
});
