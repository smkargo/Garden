// Run from project root with the generated release served at localhost:18286.
// Install playwright-core under Tests/WebGL and run with chrome or msedge.
import assert from "node:assert/strict";
import { setTimeout as sleep } from "node:timers/promises";
import { createRequire } from "node:module";
const { chromium } = createRequire(import.meta.url)("playwright-core");
const channel = process.argv[2];
assert(
  ["chrome", "msedge"].includes(channel),
  "Run node Tests/WebGL/phase2.mjs chrome or msedge",
);
const browser = await chromium.launch({
  channel,
  headless: true,
  args: ["--use-angle=swiftshader", "--enable-unsafe-swiftshader"],
});
const page = await browser.newPage({ viewport: { width: 800, height: 450 } });
const events = [];
page.on("console", (m) => {
  if (/WildBloom|Exception|JsLib|error/i.test(m.text())) {
    console.log(m.text().slice(0, 150));
    events.push(m.text());
  }
});
async function drag(points) {
  for (const [i, [x, y]] of points.entries()) {
    await page.mouse.move(x, y, { steps: i ? 3 : 1 });
    if (!i) await page.mouse.down();
    await sleep(330);
  }
  await page.mouse.up();
  await sleep(300);
}
async function waitEvent(s) {
  for (let i = 0; i < 70; i++) {
    if (events.some((x) => x.includes(s))) return true;
    await sleep(500);
  }
  return false;
}

const mock = channel === "chrome";
const calls = [],
  errors = [];
page.on("console", (m) => {
  const s = m.text();
  if (s.startsWith("CALL ")) {
    calls.push(s.slice(5));
    console.log(s);
  }
  if (/Exception|\[JsLib\] Error/.test(s)) errors.push(s.slice(0, 160));
});
page.on("pageerror", (e) => errors.push(e.message));
let sdkRequests = 0;
await page.route("https://sdk.crazygames.com/**", (r) => {
  sdkRequests++;
  return mock
    ? r.fulfill({
        contentType: "application/javascript",
        body: `
 window.CrazyGames={SDK:{
  init:async()=>new Promise(resolve=>setTimeout(resolve,900)),environment:'local',
  game:{settings:{muteAudio:false},gameplayStart(){console.log('CALL start')},gameplayStop(){console.log('CALL stop')},addSettingsChangeListener(){}},
  ad:{hasAdblock:async()=>false,addAdblockPopupListener(){}}
 }};`,
      })
    : r.abort();
});
// Tap the Web Audio output inside this test page without changing playback.
await page.addInitScript(() => {
  const orig = AudioNode.prototype.connect;
  window.outputs = [];
  AudioNode.prototype.connect = function (target, ...args) {
    if (target instanceof AudioDestinationNode) {
      const meter = this.context.createAnalyser();
      orig.call(this, meter);
      outputs.push(meter);
    }
    return orig.call(this, target, ...args);
  };
  window.level = () => {
    const values = new Float32Array(2048);
    return outputs.map((m) => {
      m.getFloatTimeDomainData(values);
      return [m.context.state, Math.max(...values.map(Math.abs))];
    });
  };
});
const snap = async (name) =>
  page.screenshot({ path: "Builds/phase2-" + channel + "-" + name + ".png" });
const click = async (x, y) => {
  await page.mouse.click(x, y, { delay: 200 });
  await sleep(850);
};
const audio = async (label) => {
  let levels = await page.evaluate(() => level());
  console.log(label, JSON.stringify(levels).slice(0, 200));
  return levels.some(([s, v]) => s === "running" && v > 0.0001);
};
try {
  await page.goto("http://localhost:18286/");
  assert(await waitEvent("level_1_ready"));
  await sleep(1800);
  for (const [width, height] of [
    [800, 450],
    [907, 510],
    [1280, 720],
    [1920, 1080],
    [800, 450],
  ]) {
    await page.setViewportSize({ width, height });
    await sleep(1300);
    const size = await page.evaluate(() => {
      let c = document.querySelector("canvas");
      return [
        c.width,
        c.height,
        document.body.scrollWidth,
        document.body.scrollHeight,
        !!document.querySelector(
          "#unity-fullscreen-button,#unity-footer,#loading",
        ),
      ];
    });
    console.log("layout", size);
    await snap(width);
    assert.deepEqual(size, [width, height, width, height, false]);
  }
  await click(130, 200);
  const before = await audio("active");
  await page.evaluate(() => window.dispatchEvent(new Event("blur")));
  await sleep(750);
  const away = await audio("blur");
  await page.evaluate(() => window.dispatchEvent(new Event("focus")));
  await sleep(900);
  const returned = await audio("focus");
  await click(30, 30);
  await snap("muted");
  const muted = await audio("muted");
  await click(91, 421);
  await snap("restart");
  for (const y of [160, 225, 290]) {
    await drag([
      [335, y],
      [400, y],
      [465, y],
    ]);
    await sleep(650);
  }
  await snap("played");
  assert(await waitEvent("level_1_completed"));
  await sleep(3200);
  await snap("win");
  console.log("SDK events", calls);
  if (mock) assert.deepEqual(calls, ["start", "stop", "start", "stop"]);
  events.length = 0;
  calls.length = 0;
  await page.reload();
  assert(await waitEvent("level_2_started"));
  await sleep(1800);
  await click(130, 200);
  await snap("resume");
  const persisted = await audio("after reload");
  await click(30, 30);
  const restored = await audio("unmuted");
  await click(770, 29);
  await sleep(1300);
  await snap("home");
  if (mock) assert.deepEqual(calls, ["start", "stop"]);
  console.log({ before, away, returned, muted, persisted, restored });
  assert(sdkRequests >= 2, "Expected SDK request at startup and after reload");
  assert.deepEqual(errors, []);
  assert(
    before && !away && returned && !muted && !persisted && restored,
    "audio checks",
  );
  console.log(channel, "PASS");
} finally {
  await browser.close();
}
