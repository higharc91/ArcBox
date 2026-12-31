import { callings, peoples } from "../../../../../content/tactics/base/lore/world.json";

const races = new Map(peoples.map(entry => [entry.race, entry.summary]));
const classes = new Map(callings.map(entry => [entry.class, entry.summary]));
const subclasses = new Map(callings.flatMap(entry => Object.entries(entry.subclasses).filter(
  (pair): pair is [string, string] => typeof pair[1] === "string",
)));

export const raceLore = (id: string) => races.get(id);
export const classLore = (id: string) => classes.get(id);
export const subclassLore = (id: string) => subclasses.get(id);
