import { callings } from "../../../../../content/tactics/base/lore/world.json";

const classes = new Map(callings.map(entry => [entry.class, entry.summary]));
const subclasses = new Map(callings.flatMap(entry => Object.entries(entry.subclasses).filter(
  (pair): pair is [string, string] => typeof pair[1] === "string",
)));

export const classLore = (id: string) => classes.get(id);
export const subclassLore = (id: string) => subclasses.get(id);
